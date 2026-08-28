window.initializeScanner = function (elementId, dotNetRef) {
    let scanner = null;
    let selectedCamera = null;

    // Function to get available cameras
    async function getCameras() {
        try {
            const cameras = await Instascan.Camera.getCameras();
            if (cameras.length > 0) {
                // Use back camera by default
                selectedCamera = cameras[0];
                startScanner();
            } else {
                console.error('No cameras found.');
                dotNetRef.invokeMethodAsync('OnError', 'No cameras found.');
            }
        } catch (e) {
            console.error('Error getting cameras:', e);
            dotNetRef.invokeMethodAsync('OnError', 'Error accessing camera: ' + e.message);
        }
    }

    // Function to start the scanner
    function startScanner() {
        if (scanner) {
            scanner.stop();
        }

        scanner = new Instascan.Scanner({
            video: document.getElementById(elementId),
            scanPeriod: 5,
            mirror: false
        });

        scanner.addListener('scan', function (content) {
            dotNetRef.invokeMethodAsync('OnQRCodeScanned', content);
        });

        scanner.start(selectedCamera).catch(function (e) {
            console.error('Error starting scanner:', e);
            dotNetRef.invokeMethodAsync('OnError', 'Error starting scanner: ' + e.message);
        });
    }

    // Function to stop the scanner
    window.stopScanner = function () {
        if (scanner) {
            scanner.stop();
            scanner = null;
        }
    };

    // Function to switch camera
    window.switchCamera = async function () {
        try {
            const cameras = await Instascan.Camera.getCameras();
            if (cameras.length > 1) {
                const currentIndex = cameras.findIndex(c => c.id === selectedCamera.id);
                const nextIndex = (currentIndex + 1) % cameras.length;
                selectedCamera = cameras[nextIndex];
                startScanner();
            }
        } catch (e) {
            console.error('Error switching camera:', e);
            dotNetRef.invokeMethodAsync('OnError', 'Error switching camera: ' + e.message);
        }
    };

    // Start the scanner
    getCameras();
}; 