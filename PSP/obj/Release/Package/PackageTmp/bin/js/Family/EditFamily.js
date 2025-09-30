$(function () {
    $(".datepicker").datepicker(
        {
            dateFormat: 'dd/mm/yy'
        }
    );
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
//        OnUpdateHeadOfFamily();
//    } else {
//        alert('Please fill out all required fields.');
//    }
//});

function OnEditFamilyItem(element) {
    var registrationNumber = $(element).data('id');
    var url = '/YourTargetPage?RegistrationNumber=' + encodeURIComponent(registrationNumber);
    window.location.href = url;
}


$(function () {
    var d = getParameterByName("RegistrationNumber");
    var H = getParameterByName("HeadFamilyID");
    var chruchName = getParameterByName("C");
    GetFamilyData(chruchName, d,H);
    $("#ddChruchName").val()
    switch (chruchName) {
        case "1":
            $("#ddChruchName").val("");
            break;
        case "2":
            $("#ddChruchName").val("Chruch2");
            break;
        case "3":
            $("#ddChruchName").val("Chruch3");
            break;
        case "4":
            $("#ddChruchName").val("Chruch4");
            break;
        case "5":
            $("#ddChruchName").val("Chruch5");
            break;
    
    }

});
function parseJsonDate(jsonDate) {
    // Check if the date is in the expected Microsoft JSON Date format
    if (jsonDate && jsonDate.startsWith('/Date(') && jsonDate.endsWith(')/')) {
        // Extract milliseconds from the "/Date(<milliseconds>)/" format
        const milliseconds = parseInt(jsonDate.replace('/Date(', '').replace(')/', ''), 10);

        // Create a JavaScript Date object from milliseconds
        const date = new Date(milliseconds);

        // Check if the date is valid
        if (isNaN(date.getTime())) {
            console.error("Invalid date:", jsonDate);
            return null; // Return null or handle error
        }

        // Format the date as yyyy/mm/dd
        const year = date.getFullYear();
        const month = (date.getMonth() + 1).toString().padStart(2, '0'); // Adding 1 because months are 0-indexed
        const day = date.getDate().toString().padStart(2, '0');

        // Return formatted date in yyyy/mm/dd format
        return `${year}/${month}/${day}`;
    } else {
        console.error("Invalid Microsoft JSON Date format:", jsonDate);
        return null; // Return null or handle error
    }
}
function formatDotNetDate(dotNetDateStr) {
    const timestamp = parseInt(dotNetDateStr.replace("/Date(", "").replace(")/", ""));
    const dateObj = new Date(timestamp);
    return dateObj.toLocaleDateString('en-GB'); // dd/mm/yyyy
}
function renderSubscriptionTable(data) {
    debugger
    let html = '';

    if (data && data.length > 0) {
        data.forEach((item, index) => {
            html += '<tr>';
            html += '<td>' + (item.MemberId || '') + '</td>';
            html += '<td>' + (item.HeadName || '') + '</td>';
            html += '<td>' + (item.SubHeadings || '') + '</td>';
            html += '<td>' + (item.BillingYear || '') + '</td>';
            html += '<td>' + (item.Total || 0) + '</td>';
            html += '<td>' + (item.BillAmount || 0) + '</td>';
            html += '<td>' + (item.PaidAmount || 0) + '</td>';
            html += '<td>' + (item.Discount || 0) + '</td>';
            html += '<td>' + (item.DueAmount || 0) + '</td>';
            html += '<td>' + (item.PaymentMode || '') + '</td>';
            html += '<td>' + formatDotNetDate(item.CreatedDate) + '</td>';
           /* html += '<td><button class="btn btn-danger btn-sm" onclick="deleteRow(this)">Delete</button></td>';*/
            html += '</tr>';
        });
    } else {
        html = '<tr><td colspan="12" class="text-center">No subscription data found</td></tr>';
    }

    document.getElementById("subscriptionTableBody").innerHTML = html;
}
function GetFamilyData(chruchName, d,H)
{
    $.ajax({
        type: 'POST',
        url: 'GetFamilyDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, RegistrationNumber: d, HeadId:H }),
        cache: false,
        success: function (result) {
            console.log(result);
            if (result && result.message) {
                //function parseJsonDate(date) {
                //    if (!date) return '';
                //    var dt = new Date(parseInt(date.replace(/\/Date\((\d+)\)\/$/, '$1')));
                //    return dt.toISOString().split('T')[0]; // Format as yyyy-mm-dd
                //}

                // Populate form fields with head family details
                $('#txtRegistrationNumber').val(result.message.RegistrationNumber || '');
                $('#txtHeadName').val(result.message.HeadName || '');
                $('#txtPNo').val(result.message.PhoneNumber || '');
                $('#txtPersonalEmail').val(result.message.PersonalEmail || '');
                $('#txtDateofRegistration').val(parseJsonDate(result.message.DateOfRegistration) || '');
                $('#txtDateofLeaving').val(parseJsonDate(result.message.DateOfLeaving) || '');
                $('#txtHeadNativeParish').val(result.message.HeadNativeParish || '');
                $('#Zone').val(result.message.ZoneId || '').trigger('change');
                $('#txtPreviousParish').val(result.message.PreviousParish || '').trigger('change');
                $('#ddLanguageCommunity').val(result.message.LanguageCommunity || '').trigger('change');
                $('#ddResidence').val(result.message.Residence || '').trigger('change');
                $('#txtZone').val(result.message.Zone || '');
                $('#txtZoneCode').val(result.message.ZoneCode || '');
                $('#txtZonePatron').val(result.message.ZonePatron || '');
                $('#txtDNo').val(result.message.DoorNo || '');
                $('#txtStreet').val(result.message.Street || '');
                $('#txtState').val(result.message.State || '');
                $('#txtPinCode').val(result.message.PinCode || '');
                $('#txtZoneBcc').val(result.message.ZoneBcc || '');
                $('#txtPermanentDNo').val(result.message.PermanentDoorNo || '');
                $('#txtPermanentStreet').val(result.message.PermanentStreet || '');
                $('#txtPermanentState').val(result.message.PermanentState || '');
                $('#txtPermanentPin').val(result.message.PermanentPin || '');
                $('#txtZonePermanent').val(result.message.PermanentZoneBcc || '');
                $('#txtNotes').val(result.message.Notes || '');

                $('#txtResidence').val(result.message.Residence);
                $('#txtZoneAddress').val(result.message.ZonePatron);
                $('#txtCode').val(result.message.ZoneCode);

                // Populate family members table
                var familyMembers = result.message.FamilyMembers || [];
                var familyMembersHtml = '';
                if (familyMembers.length > 0) {
                    familyMembers.forEach(function (member) {
                        familyMembersHtml += '<tr>';
                        familyMembersHtml += '<td><input type="text" class="form-control" value="' + (member.Name || '') + '"></td>';
                        familyMembersHtml += '<td><select class="form-control">' +
                            '<option value="male"' + (member.Gender === 'male' ? ' selected' : '') + '>Male</option>' +
                            '<option value="female"' + (member.Gender === 'female' ? ' selected' : '') + '>Female</option>' +
                            '</select></td>';
                        familyMembersHtml += '<td><input type="text" class="form-control" value="' + (member.Relationship || '') + '"></td>';
                        familyMembersHtml += '<td><input type="checkbox"' + (member.IsFamilyHead ? ' checked' : '') + '></td>';
                        familyMembersHtml += '< <button class="btn btn-danger btn-delete">Delete</button></td>';
                        familyMembersHtml += '</tr>';
                    });
                } else {
                    familyMembersHtml = '<tr><td colspan="5">No family members found</td></tr>';
                }
                $('#familyTable tbody').html(familyMembersHtml);
                renderSubscriptionTable(result.message.SubscriprtionReportModel);
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert(thrownError);
        }
    });
}

function OnUpdateHeadOfFamily() {
    const hofViewModelObj = {
        registrationNumber: document.getElementById('txtRegistrationNumber').value,
        headName: document.getElementById('txtHeadName').value,
        phoneNumber: document.getElementById('txtPNo').value,
        personalEmail: document.getElementById('txtPersonalEmail').value,
        dateOfRegistration: document.getElementById('txtDateofRegistration').value,
        dateOfLeaving: document.getElementById('txtDateofLeaving').value,
        //headNativeParish: document.getElementById('txtHeadNativeParish').value,
        previousParish: document.getElementById('txtPreviousParish').value,
        ethnicity: document.getElementById('ddResidence').value,
        residence: document.getElementById('ddResidence').value,
        languageCommunity: document.querySelector('#ddResidence').value,
        zone: document.getElementById('Zone').value,
        zoneCode: document.getElementById('txtCode').value,
        zonePatron: document.getElementById('txtPatron').value,
        doorNo: document.getElementById('txtDNo').value,
        street: document.getElementById('txtStreet').value,
        state: document.getElementById('txtState').value,
        pinCode: document.getElementById('txtPinCode').value,
       // zoneBcc: document.getElementById('txtZone').value,
       // permanentDoorNo: document.getElementById('txtPermanentDNo').value,
       // permanentStreet: document.getElementById('txtPermanentStreet').value,
       // permanentState: document.getElementById('txtPermanentState').value,
       // permanentPin: document.getElementById('txtPermanentPin').value,
       // permanentZoneBcc: document.getElementById('txtZonePermanent').value,
        notes: document.getElementById('txtNotes') ? document.getElementById('txtNotes').value : '',
        familyMembers: getFamilyMembers(), // Function to collect family members data
        churchName: document.getElementById('ddChurchName') ? document.getElementById('ddChurchName').value : '' 
    };
    console.log(hofViewModelObj);

    $.ajax({
        type: 'POST',
        url: 'UpdateHeadOfFamily',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ hofViewModel: hofViewModelObj }),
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

//function getFamilyMembers() {
//    const familyMembers = [];
//    const table = document.getElementById('familyTable');
//    const rows = table.getElementsByTagName('tr');

//    for (let i = 1; i < rows.length; i++) { // Start from 1 to skip the header row
//        const cells = rows[i].getElementsByTagName('td');

//        // Ensure each cell contains an input element
//        const nameInput = cells[0].querySelector('input');
//        const genderInput = cells[1].querySelector('input');
//        const relationshipInput = cells[2].querySelector('input');
//        const familyHeadCheckbox = cells[3].querySelector('input');

//        familyMembers.push({
//            name: nameInput ? nameInput.value : '', // Check if input exists
//            gender: genderInput ? genderInput.value : '',
//            relationship: relationshipInput ? relationshipInput.value : '',
//            isFamilyHead: familyHeadCheckbox ? familyHeadCheckbox.checked : false
//        });
//    }

//    return familyMembers;
//}
function getFamilyMembers() {
    const familyMembers = [];
    const table = document.getElementById('familyTable');
    const rows = table.getElementsByTagName('tr');

    for (let i = 1; i < rows.length; i++) { // Start from 1 to skip the header row
        const cells = rows[i].getElementsByTagName('td');

        // Ensure there are at least 4 cells (name, gender, relationship, familyHead checkbox)
        if (cells.length >= 4) {
            const nameInput = cells[0].querySelector('input');
            const genderInput = cells[1].querySelector('input');
            const relationshipInput = cells[2].querySelector('input');
            const familyHeadCheckbox = cells[3].querySelector('input');

            familyMembers.push({
                name: nameInput ? nameInput.value : '',
                gender: genderInput ? genderInput.value : '',
                relationship: relationshipInput ? relationshipInput.value : '',
                isFamilyHead: familyHeadCheckbox ? familyHeadCheckbox.checked : false
            });
        } else {
            console.warn(`Row ${i} is missing one or more cells.`);
        }
    }

    return familyMembers;
}


function OnUpdateFatherFamily() {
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
        CertificatesNo: parseInt(getParameterByName("Id")),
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
        FamilyMemberType: "1"
    };


    $.ajax({
        type: 'POST',
        url: 'UpdateFamilyMember',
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

function OnUpdateMotherFamily() {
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
        CertificatesNo: parseInt(getParameterByName("Id")),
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
        url: 'UpdateFamilyMember',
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

function OnUpdateChildFamily() {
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
        CertificatesNo: parseInt(getParameterByName("Id")),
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
        url: 'UpdateFamilyMember',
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

function OnUpdateRelativeFamily() {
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
        CertificatesNo: parseInt(getParameterByName("Id")),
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
        url: 'UpdateFamilyMember',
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

function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}
