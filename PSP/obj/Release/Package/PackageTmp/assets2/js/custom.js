$(document).ready(function() {
    function toggleSubmenu() {
        $('.menu_item').off('click').on('click', function(event) {
            event.preventDefault();
            
            var $submenu = $(this).next('.submenu');
            
            // Close any open submenu except the clicked one
            $(this).parent().siblings().find('.submenu').slideUp();

            // Toggle the clicked submenu
            $submenu.slideToggle();
        });
    }

    toggleSubmenu();
});
