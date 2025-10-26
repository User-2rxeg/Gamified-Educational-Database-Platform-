$(document).ready(function() {
    // Automatic alert dismissal
    setTimeout(function() {
        $('.alert').fadeOut('slow');
    }, 5000);

    // Initialize tooltips
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    const tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Card animations
    $('.card').hover(
        function() { $(this).addClass('shadow-lg'); },
        function() { $(this).removeClass('shadow-lg'); }
    );

    // Badge hover effects
    $('.achievement-badge').hover(
        function() { $(this).addClass('shadow-sm'); },
        function() { $(this).removeClass('shadow-sm'); }
    );

    // Progress bar animations
    $('.progress-bar').each(function() {
        const width = $(this).attr('aria-valuenow');
        $(this).animate({
            width: width + '%'
        }, 1000);
    });

    // Notification badge update
    function updateNotificationCount() {
        $.get('/Notifications/UnreadCount', function(count) {
            const badge = $('#notification-badge');
            if (count > 0) {
                badge.text(count).show();
            } else {
                badge.hide();
            }
        });
    }
    
    // Poll for notifications every 30 seconds
    setInterval(updateNotificationCount, 30000);

    // Emotional feedback handlers
    $('.emotion-btn').click(function() {
        $(this).siblings().removeClass('active');
        $(this).addClass('active');
    });

    // Form validation enhancement
    $('form').on('submit', function() {
        const requiredFields = $(this).find('[required]');
        let isValid = true;

        requiredFields.each(function() {
            if (!$(this).val()) {
                isValid = false;
                $(this).addClass('is-invalid');
            } else {
                $(this).removeClass('is-invalid');
            }
        });

        return isValid;
    });

    // Dynamic search filtering
    $('#searchInput').on('keyup', function() {
        const value = $(this).val().toLowerCase();
        $('#searchTable tr').filter(function() {
            $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
        });
    });

    // Course enrollment confirmation
    $('.enroll-btn').click(function(e) {
        e.preventDefault();
        const courseId = $(this).data('course-id');
        const courseName = $(this).data('course-name');
        
        if (confirm(`Are you sure you want to enroll in "${courseName}"?`)) {
            $(this).closest('form').submit();
        }
    });

    // Quest deadline countdown
    $('.quest-deadline').each(function() {
        const deadline = new Date($(this).data('deadline'));
        const element = $(this);
        
        function updateCountdown() {
            const now = new Date();
            const diff = deadline - now;
            
            if (diff <= 0) {
                element.text('Expired');
                return;
            }
            
            const days = Math.floor(diff / (1000 * 60 * 60 * 24));
            const hours = Math.floor((diff % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
            element.text(`${days}d ${hours}h remaining`);
        }
        
        updateCountdown();
        setInterval(updateCountdown, 60000);
    });
});
