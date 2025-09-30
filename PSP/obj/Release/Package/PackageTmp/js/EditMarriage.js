function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

//document.addEventListener('DOMContentLoaded', function () {
//    var submitButton = document.getElementById('btnSubmit');
//    if (submitButton) {
//        submitButton.addEventListener('click', function () {
//            var isValid = true;
//            var requiredFields = document.querySelectorAll('.form-control[required]');

//            requiredFields.forEach(function (field) {
//                if (field.value.trim() === '') {
//                    isValid = false;
//                    field.classList.add('is-invalid');
//                } else {
//                    field.classList.remove('is-invalid');
//                }
//            });

//            if (isValid) {
//                updateMarriageDetails();
//            } else {
//                alert('Please fill out all required fields.');
//            }
//        });
//    } else {
//        console.warn('Button with ID btnSubmit not found.');
//    }
//});

$(function () {
    var RegistrationNo = getParameterByName("RegistrationNo");
    var ChurchName = getParameterByName("ChurchName");
    if (RegistrationNo && ChurchName) {
        GetMarriageDetailsData(RegistrationNo, ChurchName);
    }
});
function convertMSJsonDateToFormatted(msJsonDate) {
    if (!msJsonDate) return "";

    const timestamp = parseInt(msJsonDate.replace(/\/Date\((\d+)\)\//, "$1"));
    const date = new Date(timestamp);

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
}

function GetMarriageDetailsData(RegistrationNo, ChurchName) {
    $.ajax({
        type: 'POST',
        url: 'GetmarriageDetails', 
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ RegistrationNo: RegistrationNo, ChurchName: ChurchName }), 
        success: function (result) {

            console.log(result)
          
            if (result && result.message) {
                debugger
                var marriageDetails = result.message; 
                $('#txtMarriageNumber').val(marriageDetails.RegistrationNo || '');
                $('#txtPlaceMarriage').val(marriageDetails.PlaceOfMarriage || '');
                $('#txtDOM').val(convertMSJsonDateToFormatted(marriageDetails.DateOfMarriage) || '');
                $('#txtMinisterMarriage').val(marriageDetails.MinisterOfMarriage || '');
                $('#txtChurchMarriage').val(marriageDetails.ChurchOfMarriage || '');

                $('#txtConversion').prop('checked', marriageDetails.IsReligionConversion === 'Yes');
                $('#conversionValue').val(marriageDetails.IsReligionConversion || '');

                $('#txtBridegroomBaptismParish').val(marriageDetails.BridegroomBaptismParish || '');
                $('#txtBrideBaptismParish').val(marriageDetails.BrideBaptismParish || '');
                $('#txtBridegroomParish').val(marriageDetails.BridegroomParish || '');
                $('#txtBrideParish').val(marriageDetails.BrideParish || '');

                $('#txtBrideName').val(marriageDetails.BrideName || '');
                $('#txtBridegroomName').val(marriageDetails.BridegroomName || '');
                $('#txtBridegroomSurname').val(marriageDetails.BridegroomSurname || '');
                $('#txtBrideSurname').val(marriageDetails.BrideSurname || '');
                $('#txtBridegroomDOB').val(convertMSJsonDateToFormatted(marriageDetails.BridegroomDOB) || '');
                $('#txtBrideDOB').val(convertMSJsonDateToFormatted(marriageDetails.BrideDOB) || '');
                $('#txtBridegroomAge').val(marriageDetails.BridegroomAge || '');
                $('#txtBrideAge').val(marriageDetails.BrideAge || '');
                $('#txtBridegroomPOB').val(marriageDetails.BridegroomPOB || '');
                $('#txtBridePOB').val(marriageDetails.BridePOB || '');
                $('#txtBridegroomStatus').val(marriageDetails.BridegroomStatus || '');
                $('#txtBrideStatus').val(marriageDetails.BrideStatus || '');
                $('#txtBridegroomDofBaptism').val(convertMSJsonDateToFormatted(marriageDetails.BridegroomDofBaptism) || '');
                $('#txtBrideDofBaptism').val(convertMSJsonDateToFormatted(marriageDetails.BrideDofBaptism) || '');
                $('#txtBridegroomCofBaptism').val(marriageDetails.BridegroomCofBaptism || '');
                $('#txtBrideCofBaptism').val(marriageDetails.BrideCofBaptism || '');
                $('#txtBridegroomDofConfirmation').val(convertMSJsonDateToFormatted(marriageDetails.BridegroomDofConfirmation) || '');
                $('#txtBrideCofConfirmation').val(convertMSJsonDateToFormatted(marriageDetails.BrideCofConfirmation) || '');
                $('#txtBridegroomPofConfirmation').val(marriageDetails.BridegroomPofConfirmation || '');
                $('#txtBridePofConfirmation').val(marriageDetails.BridePofConfirmation || '');
                $('#txtBridegroomOccupation').val(marriageDetails.BridegroomOccupation || '');
                $('#txtBrideOccupation').val(marriageDetails.BrideOccupation || '');
                $('#txtBridegroomReAddress').val(marriageDetails.BridegroomReAddress || '');
                $('#txtBrideReAddress').val(marriageDetails.BrideReAddress || '');
                $('#txtBridegroomCountry').val(marriageDetails.BridegroomCountry || '');
                $('#txtBrideCountry').val(marriageDetails.BrideCountry || '');
                $('#txtBridegroomFName').val(marriageDetails.BridegroomFName || '');
                $('#txtBrideFName').val(marriageDetails.BrideFName || '');
                $('#txtBridegroomMName').val(marriageDetails.BridegroomMName || '');
                $('#txtBrideMName').val(marriageDetails.BrideMName || '');
                $('#txtAttendedCourse').val(marriageDetails.AttendedCourse || '');
                $('#txtBridegroomWName').val(marriageDetails.BridegroomWName || '');
                $('#txtBrideWName').val(marriageDetails.BrideWName || '');
                $('#txtBridegroomDomicile').val(marriageDetails.BridegroomDomicile || '');
                $('#txtBrideDomicile').val(marriageDetails.BrideDomicile || '');
                $('#txtBannLicence').val(marriageDetails.BannLicence || '');
                $('#txtImpediments').val(marriageDetails.Impediments || '');
                $('#txtNotes').val(marriageDetails.Notes || '');

                if (marriageDetails.MarriageReport && marriageDetails.MarriageReport.length > 0) {
                    var report = marriageDetails.MarriageReport[0];
                    $('#txtIssueDate').val(convertMSJsonDateToFormatted(report.IssueDate) || '');
                    $('#txtRemark').val(report.Remark || '');
                }
            } else {
                console.warn('No data found or message is empty.');
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.error('Error Status:', xhr.status);
            console.error('Error Thrown:', thrownError);
            console.error('Response Text:', xhr.responseText);
            alert('An error occurred. Check console for details.');
        }
    });
}

function updateMarriageDetails() {
    function formatDate(dateStr) {
        var date = new Date(dateStr);
        if (date instanceof Date && !isNaN(date)) {
            var day = ("0" + date.getDate()).slice(-2);
            var month = ("0" + (date.getMonth() + 1)).slice(-2);
            var year = date.getFullYear();
            return year + "-" + month + "-" + day;
        }
        return ""; 
    }
    var marriageData = {
        ChurchName: $('#ddChurchName').val(),
        RegistrationNo: $('#txtMarriageNumber').val(),
        PlaceOfMarriage: $('#txtPlaceMarriage').val(),
        DateOfMarriage: formatDate($('#txtDOM').val()),
        MinisterOfMarriage: $('#txtMinisterMarriage').val(),
        ChurchOfMarriage: $('#txtChurchMarriage').val(),
        IsReligionConversion: $('#txtConversion').prop('checked') ? 'Yes' : 'No',
        BridegroomBaptismParish: $('#txtBridegroomBaptismParish').val(),
        BrideBaptismParish: $('#txtBrideBaptismParish').val(),
        BridegroomParish: $('#txtBridegroomParish').val(),
        BrideParish: $('#txtBrideParish').val(),
        BrideName: $('#txtBrideName').val(),
        BridegroomName: $('#txtBridegroomName').val(),
        BridegroomSurname: $('#txtBridegroomSurname').val(), // Ensure this ID is correct
        BrideSurname: $('#txtBrideSurname').val(), // Ensure this ID is correct
        BridegroomDOB: formatDate($('#txtBridegroomDOB').val()),
        BrideDOB: formatDate($('#txtBrideDOB').val()),
        BridegroomAge: $('#txtBridegroomAge').val(),
        BrideAge: $('#txtBrideAge').val(),
        BridegroomPOB: $('#txtBridegroomPOB').val(),
        BridePOB: $('#txtBridePOB').val(),
        BridegroomStatus: $('#txtBridegroomStatus').val(),
        BrideStatus: $('#txtBrideStatus').val(),
        BridegroomDofBaptism: formatDate($('#txtBridegroomDofBaptism').val()),
        BrideDofBaptism: formatDate($('#txtBrideDofBaptism').val()),
        BridegroomCofBaptism: $('#txtBridegroomCofBaptism').val(),
        BrideCofBaptism: $('#txtBrideCofBaptism').val(),
        BridegroomDofConfirmation: formatDate($('#txtBridegroomDofConfirmation').val()),
        BrideCofConfirmation: formatDate($('#txtBrideCofConfirmation').val()),
        BridegroomPofConfirmation: $('#txtBridegroomPofConfirmation').val(),
        BridePofConfirmation: $('#txtBridePofConfirmation').val(),
        BridegroomOccupation: $('#txtBridegroomOccupation').val(),
        BrideOccupation: $('#txtBrideOccupation').val(),
        BridegroomReAddress: $('#txtBridegroomReAddress').val(),
        BrideReAddress: $('#txtBrideReAddress').val(),
        BridegroomCountry: $('#txtBridegroomCountry').val(),
        BrideCountry: $('#txtBrideCountry').val(),
        BridegroomFName: $('#txtBridegroomFName').val(),
        BrideFName: $('#txtBrideFName').val(),
        BridegroomMName: $('#txtBridegroomMName').val(),
        BrideMName: $('#txtBrideMName').val(),
        BridegroomWName: $('#txtBridegroomWName').val(),
        BrideWName: $('#txtBrideWName').val(),
        BridegroomDomicile: $('#txtBridegroomDomicile').val(),
        BrideDomicile: $('#txtBrideDomicile').val(),
        BannLicence: $('#txtBannLicence').val(), // Make sure radio buttons are selected
        Impediments: $('#txtImpediments').val(), // Ensure ID matches
        Notes: $('#txtNotes').val(),
        MarriageReport: [
            {
                IssueDate: formatDate($('#txtIssueDate').val()),
                Notes: $('#txtNotes').val(),
                // Ensure IssueDate is in correct format
            }
        ]
    };

   // Log data to verify

    $.ajax({
        type: 'POST',
        url: 'UpdateMarriageDetails', // Ensure this is correct and matches your server endpoint
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify(marriageData),
        success: function (response) {
           
            alert(response.message);

        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert('An error occurred while updating marriage details. Check the console for details.');
            console.error('Error Status:', xhr.status);
            console.error('Error Thrown:', thrownError);
            console.error('Response Text:', xhr.responseText);
        }
    });
}

function OnAddNewHolyCommunion() {
    debugger;

    var ChruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    var DateoffirstCommunion = "";
    if ($("#txtDateFC").val() != "") {
        DateoffirstCommunion = new Date($("#txtDateFC").val());
    }
    else {
        DateoffirstCommunion = "";
    }
    var SurName = $("#txtSurName").val();
    var PlaceoffirstCommunion = $("#txtPlaceFC").val();
    var NameSurnameoffather = $("#txtFatherName").val();
    var NameSurnamofMother = $("#txtMotherName").val();
    var Residence = $("#txtResidence").val();
    var Minister = $("#txtMinister").val();
    var Remark = $("#txtRemark").val();


    var holyCommunionmViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        Name: Name,
        DateoffirstCommunion: DateoffirstCommunion,
        SurName: SurName,
        PlaceoffirstCommunion: PlaceoffirstCommunion,
        NameSurnameoffather: NameSurnameoffather,
        NameSurnamofMother: NameSurnamofMother,
        Residence: Residence,
        Minister: Minister,
        Remark: Remark
    };



    $.ajax({
        type: 'POST',
        url: 'UpdateHolyCommunion',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{holyCommunionmViewModel:" + JSON.stringify(holyCommunionmViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
           
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}