// Trigger browser download from base64-encoded bytes. Used by Import Excel template button.
window.downloadFromBytes = (fileName, base64) => {
    const link = document.createElement('a');
    link.href = 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,' + base64;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};