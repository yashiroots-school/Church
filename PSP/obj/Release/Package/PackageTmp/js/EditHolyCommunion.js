function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

////document.getElementById('btnSubmit').addEventListener('click', function () {
////    var isValid = true;
////    var requiredFields = document.querySelectorAll('.form-control[required]');

////    requiredFields.forEach(function (field) {
////        if (field.value.trim() === '') {
////            isValid = false;
////            field.classList.add('is-invalid');
////        } else {
////            field.classList.remove('is-invalid');
////        }
////    });

////    if (isValid) {
////        //  OnAddNewHolyCommunion();
////        UpdateFOC();
////    } else {
////        alert('Please fill out all required fields.');
////    }
////});

$(function () {
    debugger
    var RegistrationNo = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetHolyDetailsData(chruchName, RegistrationNo);
});

function GetHolyDetailsData(chruchName, RegistrationNo) {
    $.ajax({
        type: 'POST',
        url: 'GetAllHolyDetails',
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ chruchName: chruchName, RegistrationNo: RegistrationNo }),
        success: function (response) {
            console.log(response);
            debugger
            function parseJsonDate(jsonDate) {
                if (!jsonDate) return '';
                var matches = /\/Date\((\d+)\)\//.exec(jsonDate);
                if (matches) {
                    var date = new Date(parseInt(matches[1], 10));
                    return date.toISOString().split('T')[0]; // Format to YYYY-MM-DD
                }
                return '';
            }

            if (response && response.message) {
                var holyDetails = response.message;

                $('#ddChruchName').val(holyDetails.ChurchName || '');
                $('#txtRegistrationNumber').val(holyDetails.RegistrationNumber || '');
                $('#txtPlaceHoly').val(holyDetails.Place || '');
                $('#txtDateofFHC').val(parseJsonDate(holyDetails.DateOfFHC) || '');
                $('#txtMinisterFHC').val(holyDetails.Minister || '');
                $('#txtParishFHC').val(holyDetails.Parish || '');
                $('#txtChurchFHC').val(holyDetails.Church || '');
                $('#txtFName').val(holyDetails.FirstName || '');
                $('#txtLName').val(holyDetails.LastName || '');
                $('#txtDOB').val(parseJsonDate(holyDetails.Dob) || '');
                $('input[name="gender"][value="' + (holyDetails.Gender || '') + '"]').prop('checked', true);
                $('#txtAge').val(holyDetails.Age || '');
                $('#txtParishBaptism').val(holyDetails.ParishBaptism || '');
                $('#txtPlaceBirth').val(holyDetails.PlaceOfBirth || '');
                $('#txtPlaceBaptism').val(holyDetails.PlaceOfBaptism || '');
                $('#txtDateBaptism').val(parseJsonDate(holyDetails.DateOfBaptism) || '');
                $('#txtFather').val(holyDetails.Father || '');
                $('#txtMother').val(holyDetails.Mother || '');
                $('#txtNotes').val(holyDetails.Notes || '');

                var reportTableBody = $('#familyTable tbody');
                reportTableBody.empty();

                if (holyDetails.FHCReport && holyDetails.FHCReport.length > 0) {
                    $.each(holyDetails.FHCReport, function (index, report) {
                        var row = $('<tr></tr>');
                        row.append('<td><input type="text" class="form-control datepicker" value="' + parseJsonDate(report.IssueDate) + '" /></td>');
                        row.append('<td><textarea class="form-control">' + (report.Remark || '') + '</textarea></td>');
                        reportTableBody.append(row);
                    });
                }
            } else {
                console.warn('No data found or message is empty.');
            }

        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert('An error occurred: ' + thrownError);
        }
    });
}

function formatDate(dateString) {
    var date = new Date(dateString);
    var day = ('0' + date.getDate()).slice(-2);
    var month = ('0' + (date.getMonth() + 1)).slice(-2);
    var year = date.getFullYear();
    return year + '-' + month + '-' + day;
}

function OnUpdateBaptism()
{
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var No = $("#txtNo").val();
    var DOBaptism = "";
    if ($("#txtDOBaptism").val() != "") {
        DOBaptism = new Date($("#txtDOBaptism").val());
    }
    else {
        DOBaptism = "";
    }

    var DOB = "";
    if ($("#txtDOB").val() != "") {
        DOB = new Date($("#txtDOB").val());
    }
    else {
        DOB = "";
    }
    var Age = $("#txtAge").val();
    var PlaceOfBirth = $("#txtPlaceOfBirth").val();
    var Name = $("#txtName").val();
    var Surname = $("#txtSurname").val();
    var Sex = $("#txtSex").val();
    var FatherName = $("#txtFatherName").val();
    var FatherSurName = $("#txtFatherSurName").val();
    var MotherName = $("#txtMotherName").val();
    var MotherSurName = $("#txtMotherSurName").val();
    var Nationality = $("#txtNationality").val();
    var Domicile = $("#txtDomicile").val();
    var Occupation = $("#txtOccupation").val();
    var GodFather = $("#txtGodFather").val();
    var GodMother = $("#txtGodMother").val();
    var PlaceofBaptism = $("#txtPlaceofBaptism").val();
    var Minister = $("#txtMinister").val();
    var Remark = $("#txtRemark").val();
    var No = $("#txtNo").val();

    var baptismViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        No: No,
        DOBaptism: DOBaptism,
        DOB: DOB,
        Age: Age,
        PlaceOfBirth: PlaceOfBirth,
        Name: Name,
        Surname: Surname,
        Sex: Sex,
        FatherName: FatherName,
        FatherSurName: FatherSurName,
        MotherName: MotherName,
        MotherSurName: MotherSurName,
        Nationality: Nationality,
        Domicile: Domicile,
        Occupation: Occupation,
        GodFather: GodFather,
        GodMother: GodMother,
        PlaceofBaptism: PlaceofBaptism,
        Minister: Minister,
        Remark: Remark,
        No:No

    };



    $.ajax({
        type: 'POST',
        url: 'UpdateBaptism',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{baptismViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            alert(result.message);
            var baseUrl = "AddBaptism";
            window.location.href = baseUrl;
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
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
    var No = $("#txtNo").val();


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
        Remark: Remark,
        No:No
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

function UpdateFOC() {
    debugger
    var formData = {
        registrationNumber: $('#txtRegistrationNumber').val(),
        place: $('#txtPlaceHoly').val(),
        dateOfFHC: $('#txtDateofFHC').val(),
        minister: $('#txtMinisterFHC').val(),
        countryOfFHC: $('#txtParishFHC').val(),
        church: $('#txtChurchFHC').val(),
        firstName: $('#txtFName').val(),
        lastName: $('#txtLName').val(),
        Dob: $('#txtDOB').val(),
        gender: $('input[name="gender"]:checked').val(),
        age: $('#txtAge').val(),
        parishOfBaptism: $('#txtParishBaptism').val(),
        placeOfBirth: $('#txtPlaceBirth').val(),
        placeOfBaptism: $('#txtPlaceBaptism').val(),
        dateOfBaptism: $('#txtDateBaptism').val(),
        father: $('#txtFather').val(),
        mother: $('#txtMother').val(),
        notes: $('#txtNotes').val(),
        ChurchName: $('#ddChruchName').val(),
        FHCReport: $('#familyTable tbody').find('tr').map(function () {
            var issueDate = $(this).find('td:eq(0) input').val(); 
            var remark = $(this).find('td:eq(1) textarea').val(); 

            return {
                IssueDate: issueDate,
                Remark: remark
            };
        }).get()
    };
    console.log(formData);
    $.ajax({
        url: 'UpdateHolyCommunion',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(formData),
        success: function (response) {
            alert(response.message);
        },
        error: function (error) {
            alert('An error occurred: ' + error.responseText);
        }
    });
}
