window.PrintQRCodes = async function (fileName, qrList) {
    try {
        console.log('1');
        const items = await Promise.all(qrList.map(generateQRCode));
        console.log('2');
        async function generateQRCode({ code, name }) {
            try {
                const src = await QRCode.toDataURL(code, {
                    width: 120,
                    height: 120,
                    errorCorrectionLevel: 'H'
                });

                return `
                    <div class="qr-item">
                        <img src="${src}" alt="QR Code"/>
                        <div class="code">${code}</div>
                        <div class="name">${name ?? ''}</div>
                    </div>
                `;
            } catch (error) {
                console.error(`Lỗi tạo QR cho mã: ${code}`, error);
                return `
                    <div class="qr-item error">
                        <div class="error-message">Lỗi tạo QR: ${code}</div>
                    </div>
                `;
            }
        }
        let html = `<style>
                         .qr-grid {
                            display: flex;
                            flex-wrap: wrap;
                            gap: 5px;
                            justify-content: flex-start;
                        }
                        .qr-item {
                            width: 150px;
                            text-align: center;
                            page-break-inside: avoid;
                        }
                        .qr-item img {
                            width: 100px;
                            height: 100px;
                        }
                        .code {
                            font-size: 10px;
                            font-weight: bold;
                            word-wrap: break-word;
                        }
                        .name {
                            font-size: 8px;
                            word-wrap: break-word;
                        }
                    </style>
                <div class="qr-grid">
                    ${items.join('')}
                </div>
        `;
        console.log('3');
        const itemsPerPage = 30;

        // Tạo div tạm thời để chứa HTML
        const tempDiv = document.createElement('div');
        tempDiv.style.position = 'absolute';
        tempDiv.style.left = '-9999px';
        tempDiv.style.top = '-9999px';
        tempDiv.innerHTML = html;
        document.body.appendChild(tempDiv);

        // Tìm tất cả các phần tử có class qr-code
        const qrCodes = tempDiv.querySelectorAll('.qr-item');
        const totalQRCodes = qrCodes.length;
        console.log(`Tìm thấy ${totalQRCodes} QR code`);
        if (totalQRCodes === 0) return false;
        // Tính số trang cần thiết
        const totalPages = Math.ceil(totalQRCodes / itemsPerPage);
        console.log(`Cần ${totalPages} trang để hiển thị tất cả QR code`);

        // Khởi tạo jsPDF
        const { jsPDF } = window.jspdf;
        const pdf = new jsPDF('p', 'mm', 'a4');

        // Theo dõi tiến trình
        let processedPages = 0;

        // Xử lý từng trang
        await processNextPage(0);

        async function processNextPage(pageIndex) {
            if (pageIndex >= totalPages) {
                // Đã xử lý tất cả các trang, lưu PDF
                pdf.save(fileName + '.pdf');
                document.body.removeChild(tempDiv);
                return true;
            }

            // Tính chỉ số bắt đầu và kết thúc cho trang hiện tại
            const startIndex = pageIndex * itemsPerPage;
            const endIndex = Math.min(startIndex + itemsPerPage, totalQRCodes);

            // Tạo container cho trang hiện tại
            const pageContainer = createPageContainer(qrCodes, startIndex, endIndex, pageIndex, totalPages, totalQRCodes);
            document.body.appendChild(pageContainer);

            var canvas = await html2canvas(pageContainer, {
                scale: 2,
                useCORS: true,
                allowTaint: true,
                backgroundColor: '#FFFFFF',
                logging: false
            })

            try {
                // Thêm trang mới nếu không phải trang đầu tiên
                if (pageIndex > 0) {
                    pdf.addPage();
                }

                // Thêm canvas vào PDF
                const imgData = canvas.toDataURL('image/jpeg', 0.95);
                const imgWidth = 210; // A4 width in mm
                const imgHeight = canvas.height * imgWidth / canvas.width;
                pdf.addImage(imgData, 'JPEG', 0, 0, imgWidth, imgHeight);

                // Dọn dẹp
                document.body.removeChild(pageContainer);

                // Xử lý trang tiếp theo
                processedPages++;
                await processNextPage(pageIndex + 1);
            } catch (error) {
                console.error(`Lỗi khi xử lý trang ${pageIndex + 1}:`, error);
                document.body.removeChild(pageContainer);

                // Vẫn tiếp tục với trang tiếp theo
                processedPages++;
                await processNextPage(pageIndex + 1);
            }
        }

        // Hàm tạo container cho một trang
        function createPageContainer(qrCodes, startIndex, endIndex, pageIndex, totalPages, totalQRCodes) {
            const columns = 5;
            const rows = 6;

            // Tạo container cho trang hiện tại với kích thước cố định
            const pageContainer = document.createElement('div');
            pageContainer.style.width = '800px';
            pageContainer.style.height = '1131px'; // Tương đương A4 ở 96 DPI
            pageContainer.style.backgroundColor = '#FFFFFF';
            pageContainer.style.position = 'relative';
            pageContainer.style.boxSizing = 'border-box';
            pageContainer.style.padding = '20px'; // Padding đều các cạnh
            pageContainer.style.display = 'flex';
            pageContainer.style.flexDirection = 'column';
            pageContainer.style.left = '-9999px';

            // Tạo grid cho QR codes
            const grid = document.createElement('div');
            grid.style.display = 'grid';
            grid.style.gridTemplateColumns = `repeat(${columns}, 1fr)`;
            grid.style.gap = '10px';
            grid.style.justifyContent = 'center';
            grid.style.alignItems = 'start';
            grid.style.margin = '0 auto';
            grid.style.width = '100%';
            grid.style.height = '100%';

            if (endIndex <= 25) {
                grid.style.alignContent = 'start'; // Canh đầu theo chiều dọc
            } else {
                grid.style.alignContent = 'center'; // Canh giữa theo chiều dọc
            }

            // Thêm QR codes vào grid
            for (let i = startIndex; i < endIndex; i++) {
                const qrCode = qrCodes[i];

                // Tạo wrapper cho mỗi QR code
                const wrapper = document.createElement('div');
                wrapper.style.display = 'flex';
                wrapper.style.flexDirection = 'column';
                wrapper.style.alignItems = 'center';
                wrapper.style.justifyContent = 'space-between'; // Thay đổi thành space-between để phân bố không gian đều
                wrapper.style.padding = '10px';
                wrapper.style.border = '1px solid #ddd';
                wrapper.style.backgroundColor = '#fff';
                wrapper.style.height = '150px'; // Chiều cao cố định cho mỗi item

                // Clone QR code và thêm vào wrapper
                const qrClone = qrCode.cloneNode(true);

                // Đảm bảo QR code có kích thước phù hợp
                qrClone.style.width = '100%';
                qrClone.style.height = 'auto';
                qrClone.style.maxWidth = '100px';
                qrClone.style.maxHeight = '100px';

                wrapper.appendChild(qrClone);
                // Thêm wrapper vào grid
                grid.appendChild(wrapper);
            }
            // Thêm grid vào container
            pageContainer.appendChild(grid);
            return pageContainer;
        }
        console.log('4');
        return true;
    }
    catch (error) {
        console.error(error);
        return false;
    }
};