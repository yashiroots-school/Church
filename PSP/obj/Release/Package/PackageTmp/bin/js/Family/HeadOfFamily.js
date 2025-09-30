



//document.getElementById('btnSubmit').addEventListener('click', function (event) {
//    event.preventDefault();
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
//        AddNewHeadFamily();
//    } else {
//        alert('Please fill out all required fields.');
//    }
//});

function AddNewHeadFamily() {
    const formData = {
        churchName: '1',
        registrationNumber: document.getElementById('txtRegistrationNumber').value,
        headName: document.getElementById('txtname').value,
        phoneNumber: document.getElementById('txtPNo').value,
        personalEmail: document.getElementById('txtPersonalEmail').value,
        dateOfRegistration: document.getElementById('txtDateofRegistration').value,
        dateOfLeaving: document.getElementById('txtDateofLeaving').value,
        //headNativeParish: document.getElementById('txtHeadNativeParish').value,
        previousParish:"", //document.getElementById('txtPreviousParish').value,
        //ethnicity: document.getElementById('ddEthnicity').value,
        residence: document.getElementById('ddResidence').value,
        languageCommunity: document.getElementById('ddLanguageCommunity').value,
        zone: document.getElementById('Zone').value,
        zoneCode: document.getElementById('txtCode').value,
        zonePatron: document.getElementById('txtPatron').value,
        doorNo: document.getElementById('txtDNo').value,
        street: document.getElementById('txtStreet').value,
        state: document.getElementById('txtState').value,
        pinCode: document.getElementById('txtPinCode').value,
        zoneBcc: document.getElementById('txtZoneBcc').value,
        permanentDoorNo: document.getElementById('txtPermanentDNo').value,
        permanentStreet: document.getElementById('txtPermanentStreet').value,
        permanentState: document.getElementById('txtPermanentState').value,
        permanentPin: document.getElementById('txtPermanentPin').value,
        permanentZoneBcc: document.getElementById('txtPermanentZoneBcc').value,
        notes: document.getElementById('txtNotes') ? document.getElementById('txtNotes').value : '',
        familyMembers: getFamilyMembers(),
        churchName: document.getElementById('ddChruchName') ? document.getElementById('ddChruchName').value : ''
    };

    console.log(formData);

    $.ajax({
        url: 'AddNewHeadFamily',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(formData),
        success: function (response) {
            console.log(response);
            alert(response.message);
            if (response.message === "Success added family data") {
                location.reload();
            }
        },
        error: function (xhr, status, error) {
            console.error('Error sending data:', error);
        }
    });
}


//document.addEventListener('DOMContentLoaded', function () {
//    var form = document.getElementById('emailForm');
//    var personalEmail = document.getElementById('txtPMail');
//    var officeEmail = document.getElementById('txtOMail');
//    var emailErrors = document.getElementById('emailErrors');

//    form.addEventListener('submit', function (event) {
//        var errors = [];
//        if (!personalEmail.value) {
//            errors.push('Personal Email ID is required.');
//        } else if (!validateEmail(personalEmail.value)) {
//            errors.push('Personal Email ID is not valid.');
//        }

//        if (officeEmail.value && !validateEmail(officeEmail.value)) {
//            errors.push('Office Email ID is not valid.');
//        }

//        if (errors.length > 0) {
//            emailErrors.innerHTML = errors.join('<br>');
//            event.preventDefault(); 
//        } else {
//            emailErrors.innerHTML = ''; 
//        }
//    });

//    function validateEmail(email) {
//        var pattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
//        return pattern.test(email);
//    }
//});






//function restrictToDigits(event) {
//    var input = event.target;
//    var value = input.value;
//    var newValue = value.replace(/\D/g, ''); 
//    if (newValue !== value) {
//        input.value = newValue;
//    }
//}

//function validatePhoneNumber(id) {
//    var input = document.getElementById(id);
//    var value = input.value;
//    return value.length === 10 && /^\d+$/.test(value);
//}

//document.getElementById('txtONo').addEventListener('input', restrictToDigits);



function OnAddHeadOfFamily() {
    debugger
    var userYear = $("#txtYear").val();
    var year = new Date(userYear).getFullYear();
   
    var serialNumber = $("#txtSerialNumber").val();

    var FamilyNumber = `SJEC${serialNumber}${year}`;

   // console.log(FamilyNumber); 

    var ChruchName = $("#ddChruchName").val();
    var Surname = $("#txtSurname").val();
    var YearofjoiningOLSHParish = "";

    // Check if a value for baptism date is provided
    if ($("#txtDOBaptism").val() != "") {
        YearofjoiningOLSHParish = new Date($("#txtDOBaptism").val()).getFullYear();
    } else {
        YearofjoiningOLSHParish = "";
    }

    var Name = $("#txtname").val();
   // var Ethnicity = $("#ddEthnicity").val();
    var OfficePhoneNo = $("#txtONo").val();
    var PersonalPhoneNo = $("#txtPNo").val();
    var DoorNo = $("#txtDNo").val();
    var StreetNo = $("#txtStreet").val();
    var State = $("#txtState").val();
    var Zone = $("#txtZone").val();
    var OfficeEmail = $("#txtOMail").val();
    var PersonalEmail = $("#txtPMail").val();
  //  var DocAttached = $('input[name=optradio]:checked').parent().text();

    var DocAttached = $('input[name=optradio]:checked').parent().text().trim();


    var AddtionalInfo = $('input[name=optradioA]:checked').parent().text();
    var ExtraordinaryPersons = $("#ddExtPerson").val();
    var Residence = $("#ddResidence").val();
    var FormerParishBook = $('input[name=optradioF]:checked').parent().text();
    var Status = $("#ddStatus").val();
    var OtherDetails = $("#txtOD").val();
    var ZoneName = $("#txtZone").val();
    var ZoneCode = $("#txtCode").val();
    var ZonePatron = $("txtPatron").val();

    var hofViewModelObj = {
        ZoneName: ZoneName,
        ZoneCode: ZoneCode,
        ZonePatron: ZonePatron,
        FamilyNumber: FamilyNumber,
        ChruchName: ChruchName,
        Surname: Surname,
        Name: Name,
        //Ethnicity: Ethnicity,
        OfficePhoneNo: OfficePhoneNo,
        PersonalPhoneNo: PersonalPhoneNo,
        DoorNo: DoorNo,
        StreetNo: StreetNo,
        State: State,
        Zone: Zone,
        OfficeEmail: OfficeEmail,
        PersonalEmail: PersonalEmail,
        DocAttached: DocAttached,
        AddtionalInfo: AddtionalInfo,
        ExtraordinaryPersons: ExtraordinaryPersons,
        Residence: Residence,
        FormerParishBook: FormerParishBook,
        YearofjoiningOLSHParish: YearofjoiningOLSHParish,
        Status: Status,
        OtherDetails: OtherDetails
    };

    $.ajax({
        type: 'POST',
        url: 'SaveNewHeadOfFamily',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ hofViewModel: hofViewModelObj }),
        success: function (result) {
            var c = parseInt(result.message);
            if (c > 0) {
                $("#hdnHOFID").val(result.message);
                $("#btnRelativeSubmit").show();
                $("#btnChildSubmit").show();
                $("#btnMotherSubmit").show();
                $("#btnFatherSubmit").show();
                $("#ddChruchName").attr('disabled', 'disabled');
                alert("Successfully data saved. Certificates No:-" + result.message);
                window.location.href = "/PSPFamily/AddFamily";
            } else {
                $("#hdnHOFID").val('');
                $("#btnRelativeSubmit").hide();
                $("#btnChildSubmit").hide();
                $("#btnMotherSubmit").hide();
                $("#btnFatherSubmit").hide();
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert(thrownError);
        }
    });
}

//document.getElementById('btnSubmit2').addEventListener('click', function () {
//    var isValid = true;
//    var requiredFields = document.querySelectorAll('.form-control[required]');

//    requiredFields.forEach(function (field) {
//        console.log(`Field ID: ${field.id}, Value: ${field.value}`);
//        if (field.value.trim() === '') {
//            isValid = false;
//            field.classList.add('is-invalid');
//        } else {
//            field.classList.remove('is-invalid');
//        }
//    });

//    if (isValid) {
//        console.log('Validation passed.'); // Debugging line
//        OnAddFatherFamily();
//    } else {
//        console.log('Validation failed.'); // Debugging line
//        alert('Please fill out all required fields.');
//    }
//});

function OnAddFatherFamily()
{
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var CertificatesNo = $("#hdnHOFID").val();
    var Name = $("#txtNameF").val();
    var DateofBirth = "";
    if ($("#txtDOBF").val() != "") {
        DateofBirth = new Date($("#txtDOBF").val());
    }
    else {
        DateofBirth = "";
    }
    var Country = $("#ddPOBCF").val();
    var Place = $("#txtPOBF").val();
    var DateofBaptism = "";
    if ($("#txtDOBaF").val() != "") {
        DateofBaptism = new Date($("#txtDOBaF").val());
    }
    else {
        DateofBaptism = "";
    }
    var PBChruchName = $("#txtPOBCNF").val();
    var PBChruchPlace = $("#txtPOBCPF").val();
    var Sex = $("#txtSexF").val();
    var GodFather = $("#txtGodFatherF").val();
    var GodMother = $("#txtGodMotherF").val();
    var DateofConfirmation = "";
    if ($("#txtDOCF").val() != "") {
        DateofConfirmation = new Date($("#txtDOCF").val());
    }
    else {
        DateofConfirmation = "";
    }

    var PCChruchName = $("#txtPOCCNF").val();
    var PCChruchPlace = $("#txtPOCCPF").val();
    var PCChruchPristName = $("#txtPOCPNF").val();

    var Dateoffirstcommunion = "";
    if ($("#txtDOFCF").val() != "") {
        Dateoffirstcommunion = new Date($("#txtDOFCF").val());
    }
    else {
        Dateoffirstcommunion = "";
    }
    var PCOChruchName = $("#txtPCCNF").val();
    var PCOChruchPlace = $("#txtPCCPF").val();
    var Nameoftheschools = $("#txtNOSF").val();
    var Placeoftheschools = $("#txtPOSF").val();
    var Qualification = $("#ddQualificationF").val();
    var Occupation = $("#ddOccupationF").val();
    var DateofMarriage = "";
    if ($("#txtDOMF").val() != "") {
        DateofMarriage = new Date($("#txtDOMF").val());
    }
    else {
        DateofMarriage = "";
    }
    var PMChruchName = $("#txtPOMCNF").val();
    var PMChruchPlace = $("#txtPOMCPF").val();
    var MassPreferance = $("#ddMassPreF").val();
    var ChurchActivities = $("#ddChruchActF").val();
    var DateofAnointment = "";
    if ($("#txtDOAF").val() != "") {
        DateofAnointment = new Date($("#txtDOAF").val());
    }
    else {
        DateofAnointment = "";
    }
    var PlaceofAnointment = $("#txtPOAF").val();
    var DateofDeath = "";
    if ($("#txtDODF").val() != "") {
        DateofDeath = new Date($("#txtDODF").val());
    }
    else {
        DateofDeath = "";
    }
    var Cemetary = $("#txtCementaryF").val();
    var OtherDetails = $("#txtODF").val();

    var fViewModelObj = {
        CertificatesNo: CertificatesNo,
        ChruchName: ChruchName,
        Name: Name,
        DateofBirth: DateofBirth,
        Country: Country,
        Place: Place,
        DateofBaptism: DateofBaptism,
        PBChruchName: PBChruchName,
        PBChruchPlace: PBChruchPlace,
        Sex: Sex,
        GodFather: GodFather,
        GodMother: GodMother,
        DateofConfirmation: DateofConfirmation,
        PCChruchName: PCChruchName,
        PCChruchPlace: PCChruchPlace,
        PCChruchPristName: PCChruchPristName,
        Dateoffirstcommunion: Dateoffirstcommunion,
        PCOChruchName: PCOChruchName,
        PCOChruchPlace: PCOChruchPlace,
        Nameoftheschools: Nameoftheschools,
        Placeoftheschools: Placeoftheschools,
        Qualification: Qualification,
        Occupation: Occupation,
        DateofMarriage: DateofMarriage,
        PMChruchName: PMChruchName,
        PMChruchPlace: PMChruchPlace,
        MassPreferance: MassPreferance,
        ChurchActivities: ChurchActivities,
        DateofAnointment: DateofAnointment,
        PlaceofAnointment: PlaceofAnointment,
        DateofDeath: DateofDeath,
        Cemetary: Cemetary,
        OtherDetails: OtherDetails,
        FamilyMemberType:"1"
    };


    $.ajax({
        type: 'POST',
        url: 'SaveNewFamilyMember',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{fViewModelObj:" + JSON.stringify(fViewModelObj) + "}",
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
//document.getElementById('btnSubmit3').addEventListener('click', function () {
//    var isValid = true;
//    var requiredFields = document.querySelectorAll('.form-control[required]');

//    requiredFields.forEach(function (field) {
//        console.log(`Field ID: ${field.id}, Value: ${field.value}`);
//        if (field.value.trim() === '') {
//            isValid = false;
//            field.classList.add('is-invalid');
//        } else {
//            field.classList.remove('is-invalid');
//        }
//    });

//    if (isValid) {
//        console.log('Validation passed.'); // Debugging line
//        OnAddMotherFamily();
//    } else {
//        console.log('Validation failed.'); // Debugging line
//        alert('Please fill out all required fields.');
//    }
//});
function OnAddMotherFamily() {
    var ChruchName = $("#ddChruchName").val();
    var CertificatesNo = $("#hdnHOFID").val();
    var Name = $("#txtNameM").val();
    var DateofBirth = "";
    if ($("#txtDOBM").val() != "") {
        DateofBirth = new Date($("#txtDOBM").val());
    }
    else {
        DateofBirth = "";
    }
    var Country = $("#ddPOBCM").val();
    var Place = $("#txtPOBM").val();
    var DateofBaptism = "";
    if ($("#txtDOBaM").val() != "") {
        DateofBaptism = new Date($("#txtDOBaM").val());
    }
    else {
        DateofBaptism = "";
    }
    var PBChruchName = $("#txtPOBCNM").val();
    var PBChruchPlace = $("#txtPOBCPM").val();
    var Sex = $("#txtSexM").val();
    var GodFather = $("#txtGodFatherM").val();
    var GodMother = $("#txtGodMotherM").val();
    var DateofConfirmation = "";
    if ($("#txtDOCM").val() != "") {
        DateofConfirmation = new Date($("#txtDOCM").val());
    }
    else {
        DateofConfirmation = "";
    }

    var PCChruchName = $("#txtPOCCNM").val();
    var PCChruchPlace = $("#txtPOCCPM").val();
    var PCChruchPristName = $("#txtPOCPNM").val();

    var Dateoffirstcommunion = "";
    if ($("#txtDOFCM").val() != "") {
        Dateoffirstcommunion = new Date($("#txtDOFCM").val());
    }
    else {
        Dateoffirstcommunion = "";
    }
    var PCOChruchName = $("#txtPCCNM").val();
    var PCOChruchPlace = $("#txtPCCPM").val();
    var Nameoftheschools = $("#txtNOSM").val();
    var Placeoftheschools = $("#txtPOSM").val();
    var Qualification = $("#ddQualificationM").val();
    var Occupation = $("#ddOccupationM").val();
    var DateofMarriage = "";
    if ($("#txtDOMM").val() != "") {
        DateofMarriage = new Date($("#txtDOMM").val());
    }
    else {
        DateofMarriage = "";
    }
    var PMChruchName = $("#txtPOMCNM").val();
    var PMChruchPlace = $("#txtPOMCPM").val();
    var MassPreferance = $("#ddMassPreM").val();
    var ChurchActivities = $("#ddChruchActM").val();
    var DateofAnointment = "";
    if ($("#txtDOAM").val() != "") {
        DateofAnointment = new Date($("#txtDOAM").val());
    }
    else {
        DateofAnointment = "";
    }
    var PlaceofAnointment = $("#txtPOAM").val();
    var DateofDeath = "";
    if ($("#txtDODM").val() != "") {
        DateofDeath = new Date($("#txtDODM").val());
    }
    else {
        DateofDeath = "";
    }
    var Cemetary = $("#txtCementaryM").val();
    var OtherDetails = $("#txtODM").val();

    var fViewModelObj = {
        CertificatesNo: CertificatesNo,
        ChruchName: ChruchName,
        Name: Name,
        DateofBirth: DateofBirth,
        Country: Country,
        Place: Place,
        DateofBaptism: DateofBaptism,
        PBChruchName: PBChruchName,
        PBChruchPlace: PBChruchPlace,
        Sex: Sex,
        GodFather: GodFather,
        GodMother: GodMother,
        DateofConfirmation: DateofConfirmation,
        PCChruchName: PCChruchName,
        PCChruchPlace: PCChruchPlace,
        PCChruchPristName: PCChruchPristName,
        Dateoffirstcommunion: Dateoffirstcommunion,
        PCOChruchName: PCOChruchName,
        PCOChruchPlace: PCOChruchPlace,
        Nameoftheschools: Nameoftheschools,
        Placeoftheschools: Placeoftheschools,
        Qualification: Qualification,
        Occupation: Occupation,
        DateofMarriage: DateofMarriage,
        PMChruchName: PMChruchName,
        PMChruchPlace: PMChruchPlace,
        MassPreferance: MassPreferance,
        ChurchActivities: ChurchActivities,
        DateofAnointment: DateofAnointment,
        PlaceofAnointment: PlaceofAnointment,
        DateofDeath: DateofDeath,
        Cemetary: Cemetary,
        OtherDetails: OtherDetails,
        FamilyMemberType: "2"
    };


    $.ajax({
        type: 'POST',
        url: 'SaveNewFamilyMember',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{fViewModelObj:" + JSON.stringify(fViewModelObj) + "}",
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

function OnAddChildFamily() {
    var ChruchName = $("#ddChruchName").val();
    var CertificatesNo = $("#hdnHOFID").val();
    var Name = $("#txtNameC").val();
    var DateofBirth = "";
    if ($("#txtDOBC").val() != "") {
        DateofBirth = new Date($("#txtDOBC").val());
    }
    else {
        DateofBirth = "";
    }
    var Country = $("#ddPOBCC").val();
    var Place = $("#txtPOBC").val();
    var DateofBaptism = "";
    if ($("#txtDOBaC").val() != "") {
        DateofBaptism = new Date($("#txtDOBaC").val());
    }
    else {
        DateofBaptism = "";
    }
    var PBChruchName = $("#txtPOBCNC").val();
    var PBChruchPlace = $("#txtPOBCPC").val();
    var Sex = $("#txtSexC").val();
    var GodFather = $("#txtGodFatherC").val();
    var GodMother = $("#txtGodMotherC").val();
    var DateofConfirmation = "";
    if ($("#txtDOCC").val() != "") {
        DateofConfirmation = new Date($("#txtDOCC").val());
    }
    else {
        DateofConfirmation = "";
    }

    var PCChruchName = $("#txtPOCCNC").val();
    var PCChruchPlace = $("#txtPOCCPC").val();
    var PCChruchPristName = $("#txtPOCPNC").val();

    var Dateoffirstcommunion = "";
    if ($("#txtDOFCC").val() != "") {
        Dateoffirstcommunion = new Date($("#txtDOFCC").val());
    }
    else {
        Dateoffirstcommunion = "";
    }
    var PCOChruchName = $("#txtPCCNC").val();
    var PCOChruchPlace = $("#txtPCCPC").val();
    var Nameoftheschools = $("#txtNOSC").val();
    var Placeoftheschools = $("#txtPOSC").val();
    var Qualification = $("#ddQualificationC").val();
    var Occupation = $("#ddOccupationC").val();
    var DateofMarriage = "";
    if ($("#txtDOMC").val() != "") {
        DateofMarriage = new Date($("#txtDOMC").val());
    }
    else {
        DateofMarriage = "";
    }
    var PMChruchName = $("#txtPOMCNC").val();
    var PMChruchPlace = $("#txtPOMCPC").val();
    var MassPreferance = $("#ddMassPreC").val();
    var ChurchActivities = $("#ddChruchActC").val();
    var DateofAnointment = "";
    if ($("#txtDOAC").val() != "") {
        DateofAnointment = new Date($("#txtDOAC").val());
    }
    else {
        DateofAnointment = "";
    }
    var PlaceofAnointment = $("#txtPOAC").val();
    var DateofDeath = "";
    if ($("#txtDODC").val() != "") {
        DateofDeath = new Date($("#txtDODC").val());
    }
    else {
        DateofDeath = "";
    }
    var Cemetary = $("#txtCementaryC").val();
    var OtherDetails = $("#txtODC").val();

    var fViewModelObj = {
        CertificatesNo: CertificatesNo,
        ChruchName: ChruchName,
        Name: Name,
        DateofBirth: DateofBirth,
        Country: Country,
        Place: Place,
        DateofBaptism: DateofBaptism,
        PBChruchName: PBChruchName,
        PBChruchPlace: PBChruchPlace,
        Sex: Sex,
        GodFather: GodFather,
        GodMother: GodMother,
        DateofConfirmation: DateofConfirmation,
        PCChruchName: PCChruchName,
        PCChruchPlace: PCChruchPlace,
        PCChruchPristName: PCChruchPristName,
        Dateoffirstcommunion: Dateoffirstcommunion,
        PCOChruchName: PCOChruchName,
        PCOChruchPlace: PCOChruchPlace,
        Nameoftheschools: Nameoftheschools,
        Placeoftheschools: Placeoftheschools,
        Qualification: Qualification,
        Occupation: Occupation,
        DateofMarriage: DateofMarriage,
        PMChruchName: PMChruchName,
        PMChruchPlace: PMChruchPlace,
        MassPreferance: MassPreferance,
        ChurchActivities: ChurchActivities,
        DateofAnointment: DateofAnointment,
        PlaceofAnointment: PlaceofAnointment,
        DateofDeath: DateofDeath,
        Cemetary: Cemetary,
        OtherDetails: OtherDetails,
        FamilyMemberType: "3"
    };


    $.ajax({
        type: 'POST',
        url: 'SaveNewFamilyMember',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{fViewModelObj:" + JSON.stringify(fViewModelObj) + "}",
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

function OnAddRelativeFamily() {
    var ChruchName = $("#ddChruchName").val();
    var CertificatesNo = $("#hdnHOFID").val();
    var Name = $("#txtNameR").val();
    var DateofBirth = "";
    if ($("#txtDOBR").val() != "") {
        DateofBirth = new Date($("#txtDOBR").val());
    }
    else {
        DateofBirth = "";
    }
    var Country = $("#ddPOBCR").val();
    var Place = $("#txtPOBR").val();
    var DateofBaptism = "";
    if ($("#txtDOBaR").val() != "") {
        DateofBaptism = new Date($("#txtDOBaR").val());
    }
    else {
        DateofBaptism = "";
    }
    var PBChruchName = $("#txtPOBCNR").val();
    var PBChruchPlace = $("#txtPOBCPR").val();
    var Sex = $("#txtSexR").val();
    var GodFather = $("#txtGodFatherR").val();
    var GodMother = $("#txtGodMotherR").val();
    var DateofConfirmation = "";
    if ($("#txtDOCCR").val() != "") {
        DateofConfirmation = new Date($("#txtDOCR").val());
    }
    else {
        DateofConfirmation = "";
    }

    var PCChruchName = $("#txtPOCCNR").val();
    var PCChruchPlace = $("#txtPOCCPR").val();
    var PCChruchPristName = $("#txtPOCPNR").val();

    var Dateoffirstcommunion = "";
    if ($("#txtDOFCR").val() != "") {
        Dateoffirstcommunion = new Date($("#txtDOFCR").val());
    }
    else {
        Dateoffirstcommunion = "";
    }
    var PCOChruchName = $("#txtPCCNR").val();
    var PCOChruchPlace = $("#txtPCCPR").val();
    var Nameoftheschools = $("#txtNOSR").val();
    var Placeoftheschools = $("#txtPOSR").val();
    var Qualification = $("#ddQualificationR").val();
    var Occupation = $("#ddOccupationR").val();
    var DateofMarriage = "";
    if ($("#txtDOMR").val() != "") {
        DateofMarriage = new Date($("#txtDOMR").val());
    }
    else {
        DateofMarriage = "";
    }
    var PMChruchName = $("#txtPOMCNR").val();
    var PMChruchPlace = $("#txtPOMCPR").val();
    var MassPreferance = $("#ddMassPreR").val();
    var ChurchActivities = $("#ddChruchActR").val();
    var DateofAnointment = "";
    if ($("#txtDOAR").val() != "") {
        DateofAnointment = new Date($("#txtDOAR").val());
    }
    else {
        DateofAnointment = "";
    }
    var PlaceofAnointment = $("#txtPOAR").val();
    var DateofDeath = "";
    if ($("#txtDODR").val() != "") {
        DateofDeath = new Date($("#txtDODR").val());
    }
    else {
        DateofDeath = "";
    }
    var Cemetary = $("#txtCementaryR").val();
    var OtherDetails = $("#txtODR").val();

    var fViewModelObj = {
        CertificatesNo: CertificatesNo,
        ChruchName: ChruchName,
        Name: Name,
        DateofBirth: DateofBirth,
        Country: Country,
        Place: Place,
        DateofBaptism: DateofBaptism,
        PBChruchName: PBChruchName,
        PBChruchPlace: PBChruchPlace,
        Sex: Sex,
        GodFather: GodFather,
        GodMother: GodMother,
        DateofConfirmation: DateofConfirmation,
        PCChruchName: PCChruchName,
        PCChruchPlace: PCChruchPlace,
        PCChruchPristName: PCChruchPristName,
        Dateoffirstcommunion: Dateoffirstcommunion,
        PCOChruchName: PCOChruchName,
        PCOChruchPlace: PCOChruchPlace,
        Nameoftheschools: Nameoftheschools,
        Placeoftheschools: Placeoftheschools,
        Qualification: Qualification,
        Occupation: Occupation,
        DateofMarriage: DateofMarriage,
        PMChruchName: PMChruchName,
        PMChruchPlace: PMChruchPlace,
        MassPreferance: MassPreferance,
        ChurchActivities: ChurchActivities,
        DateofAnointment: DateofAnointment,
        PlaceofAnointment: PlaceofAnointment,
        DateofDeath: DateofDeath,
        Cemetary: Cemetary,
        OtherDetails: OtherDetails,
        FamilyMemberType: "4"
    };


    $.ajax({
        type: 'POST',
        url: 'SaveNewFamilyMember',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{fViewModelObj:" + JSON.stringify(fViewModelObj) + "}",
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

function OnAddFamilyFatherFamily()
{
    var ChruchName = $("#ddChruchName").val();

}






$(function () {
    $(".datepicker").datepicker(
        {
            dateFormat: 'dd/mm/yy' 
        }
    );
    //$('#tblStudent').DataTable();
   // $('#example').DataTable();
    $("#btnRelativeSubmit").hide();
    $("#btnChildSubmit").hide();
    $("#btnMotherSubmit").hide();
    $("#btnFatherSubmit").hide();

});

function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

function OnSearchFamilyByFamilyHead()
{
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtFamilyHead").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetFamilyDetailsByName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
            cache: false,
            success: function (result) {
                
                $("#tbtbody").empty();
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnViewFamilyItem(this)'>" + result.message[i].Name + "</a></td>" +
                                      "<td>" + result.message[i].Ethnicity + "</td>" +
                                      "<td>" + result.message[i].PhoneNo + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBaptismItem(this)'><i class='fa fa-edit'> </i></a></td>" +
                                      "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                }

                               

            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
    else
    {
        alert("Please select atleast one Collage Name");
    }

}


function OnSearchFamilyByEthnicity()
{
    var chruchName = $("#ddChruchName").val();
    var Name = $("#ddEthnicity").val();
    if (chruchName != "") {
        $.ajax({
            type: 'POST',
            url: 'GetFamilyDetailsByEthnicity',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
            cache: false,
            success: function (result) {

                $("#tbtbody").empty();
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnViewFamilyItem(this)'>" + result.message[i].Name + "</a></td>" +
                                      "<td>" + result.message[i].Ethnicity + "</td>" +
                                      "<td>" + result.message[i].PhoneNo + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBaptismItem(this)'><i class='fa fa-edit'> </i></a></td>" +
                                      "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                }



            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
    else {
        alert("Please select atleast one Collage Name");
    }
}

function OnEditBaptismItem(ctr)
{
   
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditFamily?Id=" + NestId + "&C=" + $("#ddChruchName").val();
     

}


function OnViewFamilyItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewFamily?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}


function OnHOFClick()
{
    var d = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetFamilyData(chruchName, d);

    $.ajax({
        type: 'POST',
        url: 'GetFamilyDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message.HOF != null) {
                $("#ddChruchName").val(result.message.HOF.ChruchName);
                $("#txtSurname").val(result.message.HOF.Surname);
                $("#txtname").val(result.message.HOF.Name);
               // $("#ddEthnicity").val(result.message.HOF.Ethnicity);
                $("#txtONo").val(result.message.HOF.OfficePhoneNo);
                $("#txtPNo").val(result.message.HOF.PersonalPhoneNo);
                $("#txtDNo").val(result.message.HOF.DoorNo);
                $("#txtStreet").val(result.message.HOF.StreetNo);
                $("#txtState").val(result.message.HOF.State);
                $("#txtZone").val(result.message.HOF.Zone);
                $("#txtOMail").val(result.message.HOF.OfficeEmail);
                $("#txtPMail").val(result.message.HOF.PersonalEmail);
                $("#ddExtPerson").val(result.message.HOF.ExtraordinaryPersons);
                $("#ddResidence").val(result.message.HOF.Residence);
                $("#txtYOJ").val(result.message.HOF.YearofjoiningOLSHParishStr);
                $("#ddStatus").val(result.message.HOF.Status);
                $("#txtOD").val(result.message.HOF.OtherDetails);
            }

            if (result != null && result.message.FD != null && result.message.FD.length > 0) {

                for (i = 0; i < result.message.FD.length; i++) {

                    if (result.message.FD[i].FamilyMemberType == "1") {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").val(result.message.FD[i].ChruchName);
                        $("#txtNameF").val(result.message.FD[i].Name);
                        $("#txtDOBF").val(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCF").val(result.message.FD[i].Country);
                        $("#txtPOBF").val(result.message.FD[i].Place);
                        $("#txtDOBaF").val(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNF").val(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPF").val(result.message.FD[i].PBChruchPlace);
                        $("#txtSexF").val(result.message.FD[i].Sex);
                        $("#txtGodFatherF").val(result.message.FD[i].GodFather);
                        $("#txtGodMotherF").val(result.message.FD[i].GodMother);
                        $("#txtDOCF").val(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNF").val(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPF").val(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNF").val(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCF").val(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSF").val(result.message.FD[i].Nameoftheschools);
                        $("#txtPCCNF").val(result.message.FD[i].PCOChruchName);
                        $("#txtPCCPF").val(result.message.FD[i].PCOChruchPlace);
                        $("#txtPOSF").val(result.message.FD[i].Placeoftheschools);
                        $("#txtQualificationF").val(result.message.FD[i].Qualification);
                        $("#ddOccupationF").val(result.message.FD[i].Occupation);
                        $("#txtDOMF").val(result.message.FD[i].DateofMarriageStr);
                        $("#txtPOMCNF").val(result.message.FD[i].PMChruchName);
                        $("#txtPOMCPF").val(result.message.FD[i].PMChruchPlace);
                        $("#ddMassPreF").val(result.message.FD[i].MassPreferance);
                        $("#ddChruchActF").val(result.message.FD[i].ChurchActivities);
                        $("#txtDOAF").val(result.message.FD[i].DateofAnointmentStr);
                        $("#txtPOAF").val(result.message.FD[i].PlaceofAnointment);
                        $("#txtDODF").val(result.message.FD[i].DateofDeathStr);
                        $("#txtCementaryF").val(result.message.FD[i].Cemetary);
                        $("#txtODF").val(result.message.FD[i].OtherDetails);

                    }
                    if (result.message.FD[i].FamilyMemberType == "2") {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").val(result.message.FD[i].ChruchName);
                        $("#txtNameM").val(result.message.FD[i].Name);
                        $("#txtDOBM").val(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCM").val(result.message.FD[i].Country);
                        $("#txtPOBM").val(result.message.FD[i].Place);
                        $("#txtDOBaM").val(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNM").val(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPM").val(result.message.FD[i].PBChruchPlace);
                        $("#txtSexM").val(result.message.FD[i].Sex);
                        $("#txtGodFatherM").val(result.message.FD[i].GodFather);
                        $("#txtGodMotherM").val(result.message.FD[i].GodMother);
                        $("#txtDOCM").val(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNM").val(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPM").val(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNM").val(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCM").val(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSM").val(result.message.FD[i].Nameoftheschools);
                        $("#txtPCCNM").val(result.message.FD[i].PCOChruchName);
                        $("#txtPCCPM").val(result.message.FD[i].PCOChruchPlace);
                        $("#txtPOSM").val(result.message.FD[i].Placeoftheschools);
                        $("#txtQualificationM").val(result.message.FD[i].Qualification);
                        $("#ddOccupationM").val(result.message.FD[i].Occupation);
                        $("#txtDOMM").val(result.message.FD[i].DateofMarriageStr);
                        $("#txtPOMCNM").val(result.message.FD[i].PMChruchName);
                        $("#txtPOMCPM").val(result.message.FD[i].PMChruchPlace);
                        $("#ddMassPreM").val(result.message.FD[i].MassPreferance);
                        $("#ddChruchActM").val(result.message.FD[i].ChurchActivities);
                        $("#txtDOAM").val(result.message.FD[i].DateofAnointmentStr);
                        $("#txtPOAM").val(result.message.FD[i].PlaceofAnointment);
                        $("#txtDODM").val(result.message.FD[i].DateofDeathStr);
                        $("#txtCementaryM").val(result.message.FD[i].Cemetary);
                        $("#txtODM").val(result.message.FD[i].OtherDetails);

                    }
                    if (result.message.FD[i].FamilyMemberType == "3") {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").val(result.message.FD[i].ChruchName);
                        $("#txtNameC").val(result.message.FD[i].Name);
                        $("#txtDOBC").val(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCC").val(result.message.FD[i].Country);
                        $("#txtPOBC").val(result.message.FD[i].Place);
                        $("#txtDOBaC").val(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNC").val(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPC").val(result.message.FD[i].PBChruchPlace);
                        $("#txtSexC").val(result.message.FD[i].Sex);
                        $("#txtGodFatherC").val(result.message.FD[i].GodFather);
                        $("#txtGodMotherC").val(result.message.FD[i].GodMother);
                        $("#txtDOCC").val(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNC").val(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPC").val(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNC").val(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCC").val(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSC").val(result.message.FD[i].Nameoftheschools);
                        $("#txtPCCNC").val(result.message.FD[i].PCOChruchName);
                        $("#txtPCCPC").val(result.message.FD[i].PCOChruchPlace);
                        $("#txtPOSC").val(result.message.FD[i].Placeoftheschools);
                        $("#txtQualificationC").val(result.message.FD[i].Qualification);
                        $("#ddOccupationC").val(result.message.FD[i].Occupation);
                        $("#txtDOMC").val(result.message.FD[i].DateofMarriageStr);
                        $("#txtPOMCNC").val(result.message.FD[i].PMChruchName);
                        $("#txtPOMCPC").val(result.message.FD[i].PMChruchPlace);
                        $("#ddMassPreC").val(result.message.FD[i].MassPreferance);
                        $("#ddChruchActC").val(result.message.FD[i].ChurchActivities);
                        $("#txtDOAC").val(result.message.FD[i].DateofAnointmentStr);
                        $("#txtPOAC").val(result.message.FD[i].PlaceofAnointment);
                        $("#txtDODC").val(result.message.FD[i].DateofDeathStr);
                        $("#txtCementaryC").val(result.message.FD[i].Cemetary);
                        $("#txtODC").val(result.message.FD[i].OtherDetails);
                    }
                    if (result.message.FD[i].FamilyMemberType == "4") {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").val(result.message.FD[i].ChruchName);
                        $("#txtNameR").val(result.message.FD[i].Name);
                        $("#txtDOBR").val(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCR").val(result.message.FD[i].Country);
                        $("#txtPOBR").val(result.message.FD[i].Place);
                        $("#txtDOBaR").val(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNR").val(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPR").val(result.message.FD[i].PBChruchPlace);
                        $("#txtSexR").val(result.message.FD[i].Sex);
                        $("#txtGodFatherR").val(result.message.FD[i].GodFather);
                        $("#txtGodMotherR").val(result.message.FD[i].GodMother);
                        $("#txtDOCR").val(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNR").val(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPR").val(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNR").val(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCR").val(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSR").val(result.message.FD[i].Nameoftheschools);
                        $("#txtPCCNR").val(result.message.FD[i].PCOChruchName);
                        $("#txtPCCPR").val(result.message.FD[i].PCOChruchPlace);
                        $("#txtPOSR").val(result.message.FD[i].Placeoftheschools);
                        $("#txtQualificationR").val(result.message.FD[i].Qualification);
                        $("#ddOccupationR").val(result.message.FD[i].Occupation);
                        $("#txtDOMR").val(result.message.FD[i].DateofMarriageStr);
                        $("#txtPOMCNR").val(result.message.FD[i].PMChruchName);
                        $("#txtPOMCPR").val(result.message.FD[i].PMChruchPlace);
                        $("#ddMassPreR").val(result.message.FD[i].MassPreferance);
                        $("#ddChruchActR").val(result.message.FD[i].ChurchActivities);
                        $("#txtDOAR").val(result.message.FD[i].DateofAnointmentStr);
                        $("#txtPOAR").val(result.message.FD[i].PlaceofAnointment);
                        $("#txtDODR").val(result.message.FD[i].DateofDeathStr);
                        $("#txtCementaryR").val(result.message.FD[i].Cemetary);
                        $("#txtODR").val(result.message.FD[i].OtherDetails);
                    }
                }
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

