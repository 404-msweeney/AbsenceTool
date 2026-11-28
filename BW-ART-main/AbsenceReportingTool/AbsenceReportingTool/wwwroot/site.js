function isDevice() {
    return /android|webos|iphone|ipad|ipod|blackberry|iemobile|opera mini|mobile/i.test(navigator.userAgent);
}

function scrollBoy() {
    document.getElementById('colTop').scrollIntoView({ behavior: 'smooth' });
}