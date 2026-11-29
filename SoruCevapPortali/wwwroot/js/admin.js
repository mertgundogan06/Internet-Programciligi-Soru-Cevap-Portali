// ===================== SoruCevap - Yönetim Paneli JavaScript (AJAX) =====================

// Sayfadaki gizli formdan Anti-Forgery token'ı okunur.
// POST yapan her AJAX isteğine eklenir; controller'daki [ValidateAntiForgeryToken] bunu kontrol eder (CSRF koruması).
function getToken() {
    return $('#afToken input[name="__RequestVerificationToken"]').val();
}

// Sağ altta bildirim (toast) gösterir
function showToast(message, type) {
    type = type || 'success';
    var html = '<div class="toast align-items-center text-white bg-' + type + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
        '<div class="d-flex"><div class="toast-body">' + $('<div>').text(message).html() + '</div>' +
        '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Kapat"></button></div></div>';
    var $toast = $(html).appendTo('#toastArea');
    var toast = new bootstrap.Toast($toast[0], { delay: 4000 });
    toast.show();
    $toast.on('hidden.bs.toast', function () { $toast.remove(); });
}

$(function () {

    // Mobilde sol menüyü aç/kapat
    $('#admToggle').on('click', function () { $('#admSidebar').toggleClass('open'); });

    // ---------- AJAX: Aktif / Pasif değiştirme (kategori, soru, cevap, kullanıcı) ----------
    // Butondaki data-url adresine POST atılır, gelen JSON'a göre rozet değiştirilir. Sayfa yenilenmez.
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

    // ---------- AJAX: Silme (cevap, etiket) - satır sayfadan kaldırılır ----------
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

    // ---------- AJAX: En iyi cevap olarak işaretle / işareti kaldır ----------
    $(document).on('click', '.adm-accept', function () {
        var $btn = $(this);
        $.ajax({
            url: '/Admin/Answer/Accept',
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $('.adm-accept').removeClass('btn-success').addClass('btn-outline-success').html('<i class="bi bi-check-lg"></i> En iyi yap');
                    $('.adm-accepted-badge').addClass('d-none');
                    if (res.data) {
                        $btn.removeClass('btn-outline-success').addClass('btn-success').html('<i class="bi bi-check-lg"></i> En iyi cevap');
                        $('#row-' + $btn.data('id') + ' .adm-accepted-badge').removeClass('d-none');
                    }
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            },
            error: function () { showToast('İşlem sırasında hata oluştu.', 'danger'); }
        });
    });
});
