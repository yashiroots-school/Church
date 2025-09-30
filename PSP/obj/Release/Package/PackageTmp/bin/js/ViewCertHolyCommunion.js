function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}
$(function () {
    var RegistrationNo = getParameterByName("RegHolytismNo");
    var ChurchName = getParameterByName("ChurchName");
    GetHolyDetailsData(RegistrationNo, ChurchName);
});

function GetHolyDetailsData(RegistrationNo, ChurchName) {
    $.ajax({
        type: 'POST',
        url: 'GetAllHolyDetails',
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ RegistrationNo: RegistrationNo, chruchName: ChurchName }), // Fixed typo here
        cache: false,
        success: function (result) {
            console.log(result);
            if (result != null && result.message != null) {

                $("#txtName").html((result.message && result.message.FirstName ? result.message.FirstName : "") +
                    " " +
                    (result.message && result.message.LastName ? result.message.LastName : ""));

                $("#txtSurName").html(result.message.SurName);

                $("#txtDateFC").html(formatDate(result.message.DateOfFHC));
                $("#txtPlaceFC").html(result.message.Place);
                $("#txtFatherName").html(result.message.Father);
                $("#txtMotherName").html(result.message.Mother);
                $("#txtResidence").html(result.message.Residence);
                $("#txtMinister").html(result.message.Minister);
                $("#txtRemark").html(result.message.Remark);
                $("#txtNo").val(result.message.No);

                $("#txtPlace").html(result.message.Place);

                $("#txtTodayDate").html(formatDate(new Date())); // Use the current date
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.error('AJAX Error:', thrownError);
            alert('An error occurred while processing your request. Please try again.');
        }
    });
}

$(document).ready(function () {
    // Function to format the date as "MM/DD/YYYY"
    //function formatDate(date) {
    //    if (!date) return "";
    //    var day = date.getDate();
    //    var month = date.getMonth() + 1; // Months are zero-based
    //    var year = date.getFullYear();

    //    // Pad day and month with leading zeros if needed
    //    day = day < 10 ? '0' + day : day;
    //    month = month < 10 ? '0' + month : month;

    //    return month + '/' + day + '/' + year;
    //}
    function formatDate(dotNetDate) {
        // Extract the timestamp (including negative values)
        const match = dotNetDate.match(/-?\d+/);
        if (!match) {
            console.error("Invalid date format");
            return "Invalid date";
        }

        const timestamp = parseInt(match[0]);
        const date = new Date(timestamp);

        // Check if the date is valid
        if (isNaN(date.getTime())) {
            console.error("Invalid date value");
            return "Invalid date";
        }

        // Format date as yyyy-MM-dd
        const formattedDate = date.getFullYear() + '-' +
            String(date.getMonth() + 1).padStart(2, '0') + '-' +
            String(date.getDate()).padStart(2, '0');

        return formattedDate;
    }

    // Get today's date
    var today = new Date();

    // Format the date
    var formattedDate = formatDate(today);

    // Set the date in the HTML element with ID 'txtTodayDate'
    $("#txtTodayDate").html(formattedDate);
});



function formatDate(dateString) {
    if (!dateString) return "";
    // Assuming dateString is in "/Date(xxxxxxxx)/" format
    var matches = dateString.match(/\/Date\((\d+)\)\//);
    if (matches && matches.length > 1) {
        var timestamp = parseInt(matches[1], 10);
        var date = new Date(timestamp);
        return date.toLocaleDateString(); // Format date as needed
    }
    return dateString; // Return original if not in expected format
}


function getParameterByName(name) {
    const url = new URL(window.location.href);
    const value = url.searchParams.get(name);
    return value ? decodeURIComponent(value) : null;
}




//$(function () {
//    var RegistrationNo = getParameterByName("RegHolytismNo");
//    var ChurchName = getParameterByName("ChurchName");
//    GetHolyDetailsData1(RegistrationNo, ChurchName);
//});
//function GetHolyDetailsData1(RegistrationNo, ChurchName) {
//    $.ajax({
//        type: 'POST',
//        url: 'GetAllHolyDetails',
//        dataType: 'json',
//        contentType: 'application/json; charset=utf-8',
//        data: JSON.stringify({ RegistrationNo: RegistrationNo, ChurchName: ChurchName }),
//        cache: false,
//        success: function (result) {
//            console.log(result);
//            //debugger;
//            if (result != null && result.message != null) {
//                $("#txtName").html(result.message.Name);
//                $("#txtSurName").html(result.message.SurName);
//                $("#txtDateFC").html(result.message.DateoffirstCommunionStr);
//                $("#txtPlaceFC").html(result.message.PlaceoffirstCommunion);
//                $("#txtFatherName").html(result.message.NameSurnameoffather);
//                $("#txtMotherName").html(result.message.NameSurnamofMother);
//                $("#txtResidence").html(result.message.Residence);
//                $("#txtMinister").html(result.message.Minister);
//                $("#txtRemark").html(result.message.Remark);
//                $("#txtNo").val(result.message.No);

//            }
//        },
//        error: function (xhr, ajaxOptions, thrownError) {
//            // debugger;
//            alert(thrownError);
//        }
//    });
//}
