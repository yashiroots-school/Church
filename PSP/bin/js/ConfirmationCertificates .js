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
    $(".datepicker").datepicker();
    var d = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetVillageDetails(chruchName, d);
});

function formatDate(jsonDate) {
    if (!jsonDate) return '';

    // Agar JSON format hai (/Date(163123123123)/)
    if (jsonDate.indexOf("/Date(") === 0) {
        var timestamp = jsonDate.replace(/\/Date\((-?\d+)\)\//, '$1');
        var date = new Date(parseInt(timestamp));
        if (isNaN(date.getTime())) return jsonDate;
        return ("0" + date.getDate()).slice(-2) + "/" +
            ("0" + (date.getMonth() + 1)).slice(-2) + "/" +
            date.getFullYear();
    }

    // Agar already yyyy-MM-dd ya dd/MM/yyyy string hai
    var d = new Date(jsonDate);
    if (!isNaN(d.getTime())) {
        var day = ("0" + d.getDate()).slice(-2);
        var month = ("0" + (d.getMonth() + 1)).slice(-2);
        var year = d.getFullYear();
        return day + "/" + month + "/" + year;
    }

    return jsonDate; // fallback
}

function GetVillageDetails(chruchName, d) {
    $.ajax({
        type: 'POST',
        url: 'GetConfirmationDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        success: function (result) {
            if (result != null && result.message != null) {

                // Date formatting with formatDate function
                var consfirmation = formatDate(result.message.DateofConfirmationStr);
                var DOB = formatDate(result.message.DateofBaptismStr);

                // Assign values to HTML
                $("#txtName").html(result.message.Name || '');
                $("#txtSurName").html(result.message.Surname || '');
                $("#txtFName").html(result.message.FatherName || '');
                $("#txtMName").html(result.message.MotherName || '');
                $("#txtDOB").html(DOB);
                $("#txtPOB").html(result.message.PlaceofBaptism || '');
                $("#txtResidence").html(result.message.Residence || '');
                $("#txtGodFather").html(result.message.GodFather || '');
                $("#txtGODMother").html(result.message.GodMother || '');
                $("#txtDOC").html(consfirmation);
                $("#txtPOC").html(result.message.PlaceofConfirmation || '');
                $("#txtMOC").html(result.message.MinisterofConfirmation || '');
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert(thrownError);
        }
    });
}
