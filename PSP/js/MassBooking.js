<script>
    $(document).ready(function () {
        var debounceTimeout;

        // Load first page initially
        loadAllMassBookingRecords(1);

        // Event listener for pagination buttons
        $(document).on('click', '.pagination a', function (e) {
            e.preventDefault();
            var pageNumber = $(this).attr('data-page');
            loadAllMassBookingRecords(pageNumber);
        });

        // Debounce function for search inputs
        function debounce(func, delay, pageNumber) {
            clearTimeout(debounceTimeout);
            debounceTimeout = setTimeout(function () {
                func(pageNumber); // Always pass page number to the function
            }, delay);
        }

        // Trigger debounced AJAX call when typing in Reference Number or Name
        $('#txtReferenceNumber, #txtName').on('keyup', function () {
            debounce(loadAllMassBookingRecords, 100, 1);  // Reset to first page on search
        });

        // Trigger AJAX call immediately when date is selected
        $('#txtBookingDate').on('change', function () {
            loadAllMassBookingRecords(1);  // Reset to first page on date change
        });
    });

    function parseJsonDate(jsonDate) {
        if (!jsonDate) return '';
        var timestamp = parseInt(jsonDate.replace('/Date(', '').replace(')/', ''), 10);
        var date = new Date(timestamp);
        var year = date.getFullYear();
        var month = ('0' + (date.getMonth() + 1)).slice(-2);
        var day = ('0' + date.getDate()).slice(-2);
        return `${year}-${month}-${day}`;
    }

    function formatDate(dateString) {
        return new Date(dateString).toLocaleDateString();
    }

    function loadAllMassBookingRecords(pageNumber) {
        var pageSize = 10; // Records per page
        var referenceNumber = $("#txtReferenceNumber").val();
        var name = $("#txtName").val();
        var contactNo = $("#txtContactNo").val();
        var bookingDate = $("#txtBookingDate").val();

        var payload = {
            referenceNumber: referenceNumber,
            name: name,
            contactNo: contactNo,
            bookingDate: bookingDate,
            pageNumber: pageNumber,
            pageSize: pageSize
        };

        $.ajax({
            type: 'POST',
            url: '/MassBooking/MassBookingRecords',
            data: JSON.stringify(payload),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            cache: false,
            success: function (result) {
                var records = result.message;
                var totalRecords = records.length > 0 ? records[0].TotalRecords : 0;
                var totalPages = Math.ceil(totalRecords / pageSize);

                if (records && Array.isArray(records)) {
                    $("#tbtbody").empty();
                    var index = 1;
                    var tbodyHTML = "";
                    for (var i = 0; i < result.message.length; ++i) {
                        var item = result.message[i];
                        var bookingDate = parseJsonDate(item.BookingDate);
                        var tblHTML = "<tr>" +
                            "<td style='display:none'>" + (item.ID || '') + "</td>" +
                            "<td>" + index + "</td>" +
                            /*"<td>" + (item.ReferenceNumber || '') + "</td>" +*/
                            "<td>" + (item.Name || '') + "</td>" +
                            /*"<td>" + (item.ContactNo || '') + "</td>" +*/
                            "<td>" + bookingDate + "</td>" +
                            "<td><a href='javascript:;' data-reference-number='" + (item.ReferenceNumber || '') + "' onclick='OnCertMassBookingItem(this)' style='color:#1f68b5;'>View Receipt</a></td>" +
                            "<td><button class='btn btn-warning btn-sm' onclick='editMassBooking(" + (item.ID || '') + ")'>Edit</button></td>" +
                            "<td><button class='btn btn-danger btn-sm' onclick='deleteMassBooking(" + (item.ID || '') + ")'>Delete</button></td>" +
                            "</tr>";
                        tbodyHTML += tblHTML;
                        index++;
                    }
                    $("#tbtbody").html(tbodyHTML);
                    renderPagination(pageNumber, totalPages);
                } else {
                    console.warn("No data available or 'Message' is not an array.");
                }
            },
            error: function (xhr, ajaxOptions, thrownError) {
                alert("Error: " + thrownError);
            }
        });
    }

    function renderPagination(currentPage, totalPages) {
        var paginationHTML = '';

        if (totalPages > 1) {
            if (currentPage > 1) {
                paginationHTML += `<li><a href="#" data-page="${currentPage - 1}">&laquo;</a></li>`;
            } else {
                paginationHTML += `<li class="disabled"><a href="#">&laquo;</a></li>`;
            }

            for (var i = 1; i <= totalPages; i++) {
                if (i == currentPage) {
                    paginationHTML += `<li class="active"><a href="#">${i}</a></li>`;
                } else {
                    paginationHTML += `<li><a href="#" data-page="${i}">${i}</a></li>`;
                }
            }

            if (currentPage < totalPages) {
                paginationHTML += `<li><a href="#" data-page="${currentPage + 1}">&raquo;</a></li>`;
            } else {
                paginationHTML += `<li class="disabled"><a href="#">&raquo;</a></li>`;
            }
        }

        $('.pagination').html(paginationHTML);
    }

    function OnCertMassBookingItem(linkElement) {
        var referenceNumber = linkElement.getAttribute("data-reference-number");
        // Example: Open the receipt or show details based on the reference number
        alert('View Receipt for Reference: ' + referenceNumber);
    }

    function editMassBooking(bookingID) {
        // Example: Redirect to an edit page or show an edit form
        alert('Edit Mass Booking with ID: ' + bookingID);
    }

    function deleteMassBooking(bookingID) {
        // Example: Confirm and delete the booking record
        if (confirm('Are you sure you want to delete this record?')) {
            alert('Deleted Mass Booking with ID: ' + bookingID);
            // You can call an AJAX method to delete the booking record from the server
        }
    }
</script>
