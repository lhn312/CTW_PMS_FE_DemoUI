window.generateQRCode = function (elementId, text) {
    // Clear previous QR code
    document.getElementById(elementId).innerHTML = '';

    // Create QR code
    new QRCode(document.getElementById(elementId), {
        text: text,
        width: 128,
        height: 128,
        colorDark: "#000000",
        colorLight: "#ffffff",
        correctLevel: QRCode.CorrectLevel.H
    });
}; 