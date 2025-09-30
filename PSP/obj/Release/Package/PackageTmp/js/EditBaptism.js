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
    var RegBaptismNo = getParameterByName("RegBaptismNo");
    var chruchName = getParameterByName("C");
    GetBaptismData(chruchName, RegBaptismNo);
    //$("#ddChruchName").val()
    //switch (chruchName) {
    //    case "1":
    //        $("#ddChruchName").val("St.JOHN THE EVANLIST CHURCH");
    //        break;
    //    case "2":
    //        $("#ddChruchName").val("Chruch2");
    //        break;
    //    case "3":
    //        $("#ddChruchName").val("Chruch3");
    //        break;
    //    case "4":
    //        $("#ddChruchName").val("Chruch4");
    //        break;
    //    case "5":
    //        $("#ddChruchName").val("Chruch5");
    //        break;
    
    //}

});


//document.getElementById('btnSubmit').addEventListener('click', function () {
//    var isValid = true;
//    var requiredFields = document.querySelectorAll('.form-control[required]');

//    requiredFields.forEach(function (field) {
//        if (field.value.trim() === '') {
//            isValid = false;
//            field.classList.add('is-invalid');
//        } else {
//            field.classList.remove('is-invalid');
//        }
//    });

//    if (isValid) {
//        OnUpdateBaptism()
//    } else {
//        alert('Please fill out all required fields.');
//    }
//});

function GetBaptismData(chruchName, RegBaptismNo) {
    $.ajax({
        type: 'POST',
        url: 'GetBaptismRecord',
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ chruchName: chruchName, RegBaptismNo: RegBaptismNo }),
        success: function (result) {
            if (result && result.message) {
                function parseJsonDate(dotNetDate) {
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
                //function parseJsonDate(date) {
                //    if (!date) return '';
                //    var dt = new Date(parseInt(date.replace(/\/Date\((\d+)\)\/$/, '$1')));
                //    return dt.toISOString().split('T')[0]; 
                //}

                $('#txtRegBaptismNo').val(result.message.RegBaptismNo);
                $('#txtPlaceBaptism').val(result.message.PlaceofBaptism);
                $('#txtDateBaptism').val(parseJsonDate(result.message.DateofBaptism));
                $('#txtBaptismCountry').val(result.message.BaptismCountry);
                $('#txtMinister').val(result.message.Minister);
                $('#txtFName').val(result.message.FirstName);
                $('#txtLName').val(result.message.LastName);
                $('#txtdob').val(parseJsonDate(result.message.DOB));
                $('#txtAge').val(result.message.Age);
                $('#txtPlaceOfBirth').val(result.message.PlaceOfBirth);

                if (result.message.Gender === 'male') {
                    $('#male').prop('checked', true);
                    $('#female').prop('checked', false);
                } else if (result.message.Gender === 'female') {
                    $('#female').prop('checked', true);
                    $('#male').prop('checked', false);
                }
                $('#txtFatherName').val(result.message.FatherName);
                $('#txtMotherName').val(result.message.MotherName);
                $('#txtReligionF').val(result.message.FReligion);
                $('#txtReligionM').val(result.message.MReligion);
                $('#txtDomicileF').val(result.message.FDomicile);
                $('#txtDomicileM').val(result.message.MDomicile);
                $('#txtOccupationF').val(result.message.FOccupation);
                $('#txtOccupationM').val(result.message.MOccupation);
                $('#txtGodParent1').val(result.message.GodParent1);
                $('#txtGodParentplace1').val(result.message.GodParentplace1);
                $('#txtGodParent2').val(result.message.GodParent2);
                $('#txtGodParentplace2').val(result.message.GodParentplace2);
                $('#txtNotes').val(result.message.Notes);
                $('#txtconfirmationDate').val(parseJsonDate(result.message.ConfirmationDate));
                $('#txtconfirmationRegister').val(result.message.ConfirmationRegister);
                $('#txtconfirmationPlace').val(result.message.ConfirmationPlace);
               // $('#txtfhcDate').val(parseJsonDate(result.message.FhcDate));
                $('#txtfhcRegister').val(result.message.FhcRegister);
                $('#txtfhcPlace').val(result.message.FhcPlace);
                $('#txtmarriageDate').val(parseJsonDate(result.message.MarriageDate));
                $('#chkmarriedInParish').prop('checked', result.message.MarriedInParish);
                $('#txtmarriedRegister').val(result.message.MarriedRegister);
                $('#txtmarriagePlace').val(result.message.MarriagePlace);
                $('#txtspouse').val(result.message.Spouse);
              //  $('#txtdeathDate').val(parseJsonDate(result.message.DeathDate));
                $('#txtdeathRegister').val(result.message.DeathRegister);
                $('#txtdeathPlace').val(result.message.DeathPlace);
                $('#txtSocialOccupation').val(result.message.SocialOccupation);
                $('#txtCommunity').val(result.message.Community);
                $('#txtRemark1').val(result.message.Remark1);
                $('#txtRemark2').val(result.message.Remark2);
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert('An error occurred: ' + thrownError);
        }
    });
}



function OnUpdateBaptism() {
    function formatDate(date) {
        if (date instanceof Date && !isNaN(date)) {
            var day = ("0" + date.getDate()).slice(-2);
            var month = ("0" + (date.getMonth() + 1)).slice(-2);
            var year = date.getFullYear();
            return year + "-" + month + "-" + day;
        }
        return "";
    }
    function parseDateString(dateString) {
        if (dateString) {
            var date = new Date(dateString);
            return formatDate(date);
        }
        return null;
    }
    var ChruchName = $("#ddChruchName").val();
    var No = $("#txtRegBaptismNo").val();
    var DOBaptism = parseDateString($("#txtDateBaptism").val());
    var DOB = parseDateString($("#txtdob").val());
    var Age = $("#txtAge").val();
    var PlaceOfBirth = $("#txtPlaceOfBirth").val();
    var Sex = $("input[name='gender']:checked").val();
    var FatherName = $("#txtFatherName").val();
    var MotherName = $("#txtMotherName").val();
    var FReligion = $("#txtReligionF").val();
    var MReligion = $("#txtReligionM").val();
    var FDomicile = $("#txtDomicileF").val();
    var MDomicile = $("#txtDomicileM").val();
    var FOccupation = $("#txtOccupationF").val();
    var MOccupation = $("#txtOccupationM").val();
    var GodParent1 = $("#txtGodParent1").val();
    var GodParent2 = $("#txtGodParent2").val();
    var GodParentplace1 = $("#txtGodParentplace1").val();
    var GodParentplace2 = $("#txtGodParentplace2").val();
    var Notes = $("#txtNotes").val();
    var ConfirmationDate = parseDateString($("#txtconfirmationDate").val());
    var ConfirmationRegister = $("#txtconfirmationRegister").val();
    var ConfirmationPlace = $("#txtconfirmationPlace").val();
    var FhcDate = parseDateString($("#txtfhcDate").val());
    var FhcRegister = $("#txtfhcRegister").val();
    var FhcPlace = $("#txtfhcPlace").val();
    var MarriageDate = parseDateString($("#txtmarriageDate").val());
    var MarriedInParish = $("#chkmarriedInParish").is(":checked");
    var MarriedRegister = $("#married-register").val();


    var MarriagePlace = $("#txtmarriagePlace").val();
    var Spouse = $("#txtspouse").val();
    var DeathDate = parseDateString($("#txtdeathDate").val());
    var DeathRegister = $("#txtdeathRegister").val();
    var DeathPlace = $("#txtdeathPlace").val();
    var SocialOccupation = $("#txtSocialOccupation").val();
    var Community = $("#txtCommunity").val();
    var Remark1 = $("#txtRemark1").val();
    var Remark2 = $("#txtRemark2").val();

    var FirstName = $("#txtFName").val();
    var LastName = $("#txtLName").val();
    var PlaceofBaptism = $("#txtPlaceBaptism").val();
    // Create the object to send in the AJAX request
    var baptismViewModelObj = {
        chruchName: ChruchName,
        RegBaptismNo: No,
        PlaceofBaptism: PlaceofBaptism,
        DateofBaptism: DOBaptism,
        BaptismCountry: $("#txtBaptismCountry").val(),
        Minister: $("#txtMinister").val(),
        FirstName: FirstName,
        LastName: LastName,
        DOB: DOB,
        Age: Age ? parseInt(Age) : null,
        PlaceOfBirth: PlaceOfBirth,
        Gender: Sex,
        FatherName: FatherName,
        MotherName: MotherName,
        FReligion: FReligion,
        MReligion: MReligion,
        FDomicile: FDomicile,
        MDomicile: MDomicile,
        FOccupation: FOccupation,
        MOccupation: MOccupation,
        GodParent1: GodParent1,
        GodParent2: GodParent2,
        GodParentplace1: GodParentplace1,
        GodParentplace2: GodParentplace2,
        Notes: Notes,
        ConfirmationDate: ConfirmationDate,
        ConfirmationRegister: ConfirmationRegister,
        ConfirmationPlace: ConfirmationPlace,
        FhcDate: FhcDate,
        FhcRegister: FhcRegister,
        FhcPlace: FhcPlace,
        MarriageDate: MarriageDate,
        MarriedInParish: MarriedInParish,
        MarriedRegister: MarriedRegister,
        MarriagePlace: MarriagePlace,
        Spouse: Spouse,
        DeathDate: DeathDate,
        DeathRegister: DeathRegister,
        DeathPlace: DeathPlace,
        SocialOccupation: SocialOccupation,
        Community: Community,
        Remark1: Remark1,
        Remark2: Remark2
    };
    console.log(baptismViewModelObj);
    // Send the AJAX request
    $.ajax({
        type: 'POST',
        url: 'UpdateBaptism',
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ baptismViewModel: baptismViewModelObj }),
        success: function (result) {
            alert(result.message);
            var baseUrl = "ViewDetails";
            window.location.href = baseUrl;
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert('An error occurred: ' + thrownError);
        }
    });
}
