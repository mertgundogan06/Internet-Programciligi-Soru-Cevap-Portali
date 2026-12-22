function getToken() {
    return $('#afToken input[name="__RequestVerificationToken"]').val();
}

function showToast(message, type) {
    type = type || 'success';
    var html = '<div class="toast align-items-center text-white bg-' + type + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
        '<div class="d-flex"><div class="toast-body">' + $('<div>').text(message).html() + '</div>' +
        '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Kapat"></button></div></div>';
    var $toast = $(html).appendTo('#toastArea');
    var toast = new bootstrap.Toast($toast[0], { delay: 5000 });
    toast.show();
    $toast.on('hidden.bs.toast', function () { $toast.remove(); });
}

function escapeHtml(text) {
    return $('<div>').text(text).html();
}

$(function () {

    $('#admToggle').on('click', function () { $('#admSidebar').toggleClass('open'); });

    $(document).on('click', '.adm-toggle', function () {
        var $btn = $(this);
        $.ajax({
            url: $btn.data('url'),
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $btn.html(res.data
                        ? '<span class="badge bg-success">Aktif</span>'
                        : '<span class="badge bg-danger">Pasif</span>');
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            },
            error: function () { showToast('İşlem sırasında hata oluştu.', 'danger'); }
        });
    });

    $(document).on('click', '.adm-delete', function () {
        if (!confirm('Bu kayıt silinecek, emin misiniz?')) return;
        var $btn = $(this);
        $.ajax({
            url: $btn.data('url'),
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $('#row-' + $btn.data('id')).fadeOut(300, function () { $(this).remove(); });
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            },
            error: function () { showToast('İşlem sırasında hata oluştu.', 'danger'); }
        });
    });

    $(document).on('click', '.adm-lock', function () {
        var $btn = $(this);
        $.ajax({
            url: '/Admin/User/ToggleLock',
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $btn.html(res.data
                        ? '<span class="badge bg-danger">Engelli</span>'
                        : '<span class="badge bg-success">Aktif</span>');
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            }
        });
    });

    var connection = new signalR.HubConnectionBuilder()
        .withUrl('/genelhub')
        .withAutomaticReconnect()
        .build();

    var notifCount = 0;

    function addNotification(icon, html, link) {
        notifCount++;
        $('#notifBadge').text(notifCount).removeClass('d-none');
        $('#notifEmpty').remove();
        $('#notifList').prepend('<a class="dropdown-item small text-wrap" href="' + link + '"><i class="bi bi-' + icon + ' me-1"></i>' + html + '</a>');

        if ($('#liveFeed').length) {
            $('#feedEmpty').remove();
            $('#liveFeed').prepend('<li class="new"><i class="bi bi-' + icon + ' me-1"></i>' + html + '</li>');
        }
    }

    function bump(selector) {
        var $el = $(selector);
        if ($el.length) {
            $el.text(parseInt($el.text()) + 1).addClass('bump');
            setTimeout(function () { $el.removeClass('bump'); }, 1500);
        }
    }

    connection.on('YeniSoru', function (data) {
        addNotification('question-circle',
            '<strong>' + escapeHtml(data.user) + '</strong> yeni soru sordu: ' + escapeHtml(data.title) + ' <span class="text-muted">' + data.date + '</span>',
            '/Admin/Question/Detail/' + data.id);
        bump('#statQuestion');
        showToast('Yeni soru: ' + data.title, 'primary');
    });

    connection.on('YeniCevap', function (data) {
        addNotification('chat-left-text',
            '<strong>' + escapeHtml(data.user) + '</strong> cevap yazdı: ' + escapeHtml(data.title) + ' <span class="text-muted">' + data.date + '</span>',
            '/Admin/Question/Detail/' + data.questionId);
        bump('#statAnswer');
        showToast('Yeni cevap: ' + data.title, 'primary');
    });

    connection.on('OnlineSayisi', function (count) {
        $('#onlineCount').text(count);
    });

    connection.on('Duyuru', function (mesaj, gonderen) {
        showToast('Duyuru gönderildi: ' + mesaj, 'info');
    });

    connection.start().catch(function (err) { console.error(err.toString()); });

    $('#announceBtn').on('click', function () {
        var text = $('#announceText').val().trim();
        if (!text) { showToast('Duyuru metni boş olamaz.', 'danger'); return; }
        connection.invoke('DuyuruGonder', text)
            .then(function () { $('#announceText').val(''); })
            .catch(function (err) { showToast('Duyuru gönderilemedi: ' + err.toString(), 'danger'); });
    });
});
