// Real-time status sync via AJAX polling (every 5 seconds)
$(document).ready(function () {
    var endpoint = $('body').data('sync-endpoint');
    if (!endpoint) return;

    function updateBadge(requestId, status) {
        var $row = $('#request-' + requestId);
        if ($row.length === 0) return;

        var $badge = $row.find('.status-badge');
        if ($badge.length === 0) return;

        var currentStatus = $badge.text().trim();
        if (currentStatus !== status) {
            // Status changed!
            $badge.fadeOut(200, function () {
                $badge.removeClass('bg-secondary bg-success bg-primary');

                if (status === 'Pending') $badge.addClass('bg-secondary');
                else if (status === 'Accepted') $badge.addClass('bg-success');
                else if (status === 'Completed') $badge.addClass('bg-primary');

                $badge.text(status).fadeIn(200);
            });

            // Show toast
            showToast('Request #' + requestId + ' is now: ' + status);

            // Highlight row briefly
            $row.css('background-color', '#fff3cd');
            setTimeout(function () {
                $row.css('background-color', '');
            }, 2000);
        }
    }

    function showToast(message) {
        var toastHtml = '<div class="toast align-items-center text-white bg-success border-0" role="alert">' +
            '<div class="d-flex">' +
            '<div class="toast-body"><i class="bi bi-info-circle"></i> ' + message + '</div>' +
            '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>' +
            '</div></div>';

        if ($('#toast-container').length === 0) {
            $('body').append('<div id="toast-container" style="position:fixed; bottom:20px; right:20px; z-index:9999;"></div>');
        }
        var $toast = $(toastHtml);
        $('#toast-container').append($toast);
        var toast = new bootstrap.Toast($toast[0], { delay: 4000 });
        toast.show();
    }

    function poll() {
        $.getJSON(endpoint)
            .done(function (data) {
                if (!Array.isArray(data)) return;
                data.forEach(function (item) {
                    updateBadge(item.requestId, item.status);
                });
            })
            .fail(function () {
                console.log('Polling failed');
            });
    }

    // Poll every 5 seconds
    setInterval(poll, 5000);
});