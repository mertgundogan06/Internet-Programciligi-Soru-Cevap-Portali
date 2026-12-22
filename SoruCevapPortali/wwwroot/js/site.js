function getToken() {
    return $('#afToken input[name="__RequestVerificationToken"]').val();
}

function showToast(message, type) {
    type = type || 'success';
    var icon = type === 'success' ? 'check-circle' : (type === 'danger' ? 'exclamation-triangle' : 'megaphone');
    var html = '<div class="toast align-items-center text-white bg-' + type + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
        '<div class="d-flex"><div class="toast-body"><i class="bi bi-' + icon + ' me-1"></i> ' + $('<div>').text(message).html() + '</div>' +
        '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Kapat"></button></div></div>';
    var $toast = $(html).appendTo('#toastArea');
    var toast = new bootstrap.Toast($toast[0], { delay: 4000 });
    toast.show();
    $toast.on('hidden.bs.toast', function () { $toast.remove(); });
}

$(function () {

    $(document).on('click', '.sc-vote-btn', function () {
        var $btn = $(this);
        var $box = $btn.closest('.sc-vote');
        var type = $box.data('type');
        var url = type === 'question' ? '/Question/Vote' : '/Answer/Vote';

        $.ajax({
            url: url,
            type: 'POST',
            data: { id: $box.data('id'), value: $btn.data('value') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $box.find('.sc-vote-score').text(res.data);
                    var wasActive = $btn.hasClass('active');
                    $box.find('.sc-vote-btn').removeClass('active');
                    if (!wasActive) $btn.addClass('active');
                } else {
                    showToast(res.message, 'danger');
                }
            },
            error: function () { showToast('Bir hata oluştu.', 'danger'); }
        });
    });

    $(document).on('click', 'button.sc-accept-btn', function () {
        var $btn = $(this);
        $.ajax({
            url: '/Answer/Accept',
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $('.sc-answer').removeClass('accepted');
                    $('button.sc-accept-btn').removeClass('active');
                    if (res.data) {
                        $btn.addClass('active');
                        $btn.closest('.sc-answer').addClass('accepted');
                    }
                    showToast(res.message, 'success');
                } else {
                    showToast(res.message, 'danger');
                }
            }
        });
    });

    $(document).on('click', '.sc-answer-delete', function () {
        if (!confirm('Cevabınız silinecek, emin misiniz?')) return;
        var $btn = $(this);
        $.ajax({
            url: '/Answer/Delete',
            type: 'POST',
            data: { id: $btn.data('id') },
            headers: { 'RequestVerificationToken': getToken() },
            success: function (res) {
                if (res.status) {
                    $btn.closest('.sc-answer').fadeOut(300, function () {
                        $(this).remove();
                        $('#answerCount').text($('.sc-answer').length);
                    });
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

    connection.on('Duyuru', function (mesaj, gonderen) {
        showToast('Duyuru: ' + mesaj, 'info');
    });

    connection.start().catch(function (err) { console.error(err.toString()); });
});
