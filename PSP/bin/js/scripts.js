function initializeJS() {

    //tool tips
    jQuery('.tooltips').tooltip();

    //popovers
    jQuery('.popovers').popover();

    //custom scrollbar
        //for html
    //jQuery("html").niceScroll({styler:"fb",cursorcolor:"#007AFF", cursorwidth: '6', cursorborderradius: '10px', background: '#F7F7F7', cursorborder: '', zindex: '1000'});
    //    //for sidebar
    //jQuery("#sidebar").niceScroll({styler:"fb",cursorcolor:"#007AFF", cursorwidth: '3', cursorborderradius: '10px', background: '#F7F7F7', cursorborder: ''});
    //    // for scroll panel
    //jQuery(".scroll-panel").niceScroll({styler:"fb",cursorcolor:"#007AFF", cursorwidth: '3', cursorborderradius: '10px', background: '#F7F7F7', cursorborder: ''});
    
    //sidebar dropdown menu
    jQuery('#sidebar .sub-menu > a').click(function () {
        var last = jQuery('.sub-menu.open', jQuery('#sidebar'));        
        jQuery('.menu-arrow').removeClass('arrow_carrot-right');
        jQuery('.sub', last).slideUp(200);
        var sub = jQuery(this).next();
        if (sub.is(":visible")) {
            jQuery('.menu-arrow').addClass('arrow_carrot-right');            
            sub.slideUp(200);
        } else {
            jQuery('.menu-arrow').addClass('arrow_carrot-down');            
            sub.slideDown(200);
        }
        var o = (jQuery(this).offset());
        diff = 200 - o.top;
        if(diff>0)
            jQuery("#sidebar").scrollTo("-="+Math.abs(diff),500);
        else
            jQuery("#sidebar").scrollTo("+="+Math.abs(diff),500);
    });

    // sidebar menu toggle
    jQuery(function() {
        function responsiveView() {
            var wSize = jQuery(window).width();
            if (wSize <= 768) {
                jQuery('#container').addClass('sidebar-close');
                jQuery('#sidebar > ul').hide();
            }

            if (wSize > 768) {
                jQuery('#container').removeClass('sidebar-close');
                jQuery('#sidebar > ul').show();
            }
        }
        jQuery(window).on('load', responsiveView);
        jQuery(window).on('resize', responsiveView);
    });

    jQuery('.toggle-nav').click(function () {
        if (jQuery('#sidebar > ul').is(":visible") === true) {
            jQuery('#main-content').css({
                'margin-left': '0px'
            });
            jQuery('#sidebar').css({
                'margin-left': '-180px'
            });
            jQuery('#sidebar > ul').hide();
            jQuery("#container").addClass("sidebar-closed");
        } else {
            jQuery('#main-content').css({
                'margin-left': '180px'
            });
            jQuery('#sidebar > ul').show();
            jQuery('#sidebar').css({
                'margin-left': '0'
            });
            jQuery("#container").removeClass("sidebar-closed");
        }
    });

    //bar chart
    if (jQuery(".custom-custom-bar-chart")) {
        jQuery(".bar").each(function () {
            var i = jQuery(this).find(".value").html();
            jQuery(this).find(".value").html("");
            jQuery(this).find(".value").animate({
                height: i
            }, 2000)
        })
    }

}

jQuery(document).ready(function(){
    initializeJS();
});

//function GetTablePagging()
//{

//    var totalRows = $('#example').find('tbody tr:has(td)').length;
//    var recordPerPage = 10;
//    var totalPages = Math.ceil(totalRows / recordPerPage);
//    $('#pages').empty();
//    var $pages = $('#pages');
//    for (i = 0; i < totalPages; i++) {
//        $('<span>&nbsp;' + (i + 1) + '</span>').appendTo($pages);
//    }
//    // $pages.appendTo('#example');
//    $('.pageNumber').hover(function () {
//        $(this).addClass('focus');
//    }, function () {
//        $(this).removeClass('focus');
//    });
//    $('table').find('tbody tr:has(td)').hide();
//    var tr = $('table tbody tr:has(td)');
//    for (var i = 0; i <= recordPerPage - 1; i++) {
//        $(tr[i]).show();
//    }
//    $('span').click(function (event) {
//        $('#example').find('tbody tr:has(td)').hide();
//        var nBegin = ($(this).text() - 1) * recordPerPage;
//        var nEnd = $(this).text() * recordPerPage - 1;
//        for (var i = nBegin; i <= nEnd; i++) {
//            $(tr[i]).show();
//        }
//    });
//}



//function OnPrint() {
//   $(".tblPrint").print(/*options*/);

//}

//function OnPrint() {
//    printJS('printArea', 'html');
//}

//function OnPrint() {
//    var printContent = document.getElementById('printArea').innerHTML;
//    var originalContent = document.body.innerHTML;

//    // Create a new window for printing
//    var printWindow = window.open('', '', 'height=600,width=800');
//    printWindow.document.open();
//    printWindow.document.write('<html><head><title>Print</title>');
//    printWindow.document.write('<style>body{font-family:Arial, sans-serif;}</style>'); // Add any additional styles if needed
//    printWindow.document.write('</head><body >');
//    printWindow.document.write(printContent);
//    printWindow.document.write('</body></html>');
//    printWindow.document.close();

//    // Print the content
//    printWindow.focus(); // Needed for IE
//    printWindow.print();

//    // Close the print window after printing
//    printWindow.close();
//}


function GetTablePagging() {

    var totalRows = $('#example').find('tbody tr:has(td)').length;
    var recordPerPage = 10;
    var totalPages = Math.ceil(totalRows / recordPerPage);
    $('#pages').empty();
    var $pages = $('#pages');
    /*const visiblePages = 10;*/ // Number of visible page links

    const maxVisiblePages = 4; // Only 4 page numbers visible at a time
    var currentPage = 1;

    function renderPagination() {
        $pages.empty();
        var html = '';

        // Previous Button
        var prevDisabled = (currentPage === 1) ? ' disabled' : '';
        html += `<li class="page-item${prevDisabled}">
                <a class="page-link" href="#" data-page="${currentPage - 1}">Previous</a>
             </li>`;

        // Calculate start and end page
        var startPage = Math.max(1, currentPage - Math.floor(maxVisiblePages / 2));
        var endPage = startPage + maxVisiblePages - 1;

        if (endPage > totalPages) {
            endPage = totalPages;
            startPage = Math.max(1, endPage - maxVisiblePages + 1);
        }

        // Page Numbers Loop
        for (var i = startPage; i <= endPage; i++) {
            var activeClass = (i === currentPage) ? ' active' : '';
            html += `<li class="page-item${activeClass}">
                    <a class="page-link" href="#" data-page="${i}">${i}</a>
                 </li>`;
        }

        // Add "..." if more pages exist after endPage
        if (endPage < totalPages) {
            html += `<li class="page-item disabled"><a class="page-link">...</a></li>`;
            html += `<li class="page-item"><a class="page-link" href="#" data-page="${totalPages}">${totalPages}</a></li>`;
        }

        // Next Button
        var nextDisabled = (currentPage === totalPages) ? ' disabled' : '';
        html += `<li class="page-item${nextDisabled}">
                <a class="page-link" href="#" data-page="${currentPage + 1}">Next</a>
             </li>`;

        $pages.html(html);
    }


    // Helper to create a page link
    function createPageLink(pageNumber) {
        const $pageLink = $('<span>&nbsp;' + pageNumber + '&nbsp;</span>')
            .addClass('pageNumber')
            .data('page', pageNumber);

        $pageLink.appendTo($pages);
    }

    // Render initial pagination
    renderPagination();

    $('.pageNumber').hover(function () {
        $(this).addClass('focus');
    }, function () {
        $(this).removeClass('focus');
    });

    $('table').find('tbody tr:has(td)').hide();
    var tr = $('table tbody tr:has(td)');

    // Show the first page records
    for (var i = 0; i <= recordPerPage - 1 && i < totalRows; i++) {
        $(tr[i]).show();
    }
    $pages.on('click', '.page-link', function (e) {
        e.preventDefault();
        var page = parseInt($(this).data('page'));
        if (!isNaN(page) && page >= 1 && page <= totalPages) {
            navigateToPage(page);
        }
    });


    // Navigate to the specified page
    function navigateToPage(pageNumber) {
        currentPage = pageNumber;

        $('#example').find('tbody tr:has(td)').hide();
        var nBegin = (pageNumber - 1) * recordPerPage;
        var nEnd = Math.min(pageNumber * recordPerPage, totalRows) - 1;

        for (var i = nBegin; i <= nEnd; i++) {
            $(tr[i]).show();
        }

        renderPagination(); // Update pagination UI
    }

}

