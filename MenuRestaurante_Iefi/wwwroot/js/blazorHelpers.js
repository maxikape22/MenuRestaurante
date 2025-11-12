window.blazorHelpers = {
    showModal: function (selector) {
        var modalEl = document.querySelector(selector);
        if (!modalEl) return;
        var modal = new bootstrap.Modal(modalEl);
        modal.show();
    },
    printTicket: function (html) {
        var w = window.open('', '_blank', 'width=600,height=800');
        if (!w) return;
        w.document.write('<html><head><title>Ticket</title>');
        w.document.write('<link rel="stylesheet" href="/css/site.css">');
        w.document.write('</head><body>');
        w.document.write(html);
        w.document.write('</body></html>');
        w.document.close();
        w.focus();
        setTimeout(() => w.print(), 300);
    }
};
