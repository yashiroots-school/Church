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



document.getElementById('btnSubmit').addEventListener('click', function () {
    var isValid = true;
    var requiredFields = document.querySelectorAll('.form-control[required]');

    requiredFields.forEach(function (field) {
        if (field.value.trim() === '') {
            isValid = false;
            field.classList.add('is-invalid');
        } else {
            field.classList.remove('is-invalid');
        }
    });

    if (isValid) {
        OnUpdateBurial()
    } else {
        alert('Please fill out all required fields.');
    }
});
$(function () {
    //$(".datepicker").datepicker();
    //$('#tblStudent').DataTable();
    var d = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetBurialData(chruchName, d);
    $("#ddChruchName").val()
    switch (chruchName) {
        case "1":
            $("#ddChruchName").val("St.JOHN THE EVANLIST CHURCH");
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



function GetBurialData(chruchName,d)
{
    $.ajax({
        type: 'POST',
        url: 'GetBurialDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {                    
                    $("#txtNo").val(result.message.No);
                    $("#txtName").val(result.message.Name);
                    $("#txtSex").val(result.message.Sex);
                    $("#txtAge").val(result.message.Age);
                    $("#txtDODeath").val(result.message.DateOfDeathStr);
                    $("#txtDOBurial").val(result.message.DateOfBurialStr);
                    $("#txtPartnerName").val(result.message.PartnerName);
                    $("#txtFatherName").val(result.message.FatherName);
                    $("#txtMotherName").val(result.message.MotherName);
                    $("#txtResidence").val(result.message.Residence);
                    $("#txtCommunity").val(result.message.Community);
                    $("#txtCemetery").val(result.message.Cemetery);
                    $("#txtMinister").val(result.message.Minister);
                    $("#txtRemarks").val(result.message.Remarks);
                    $("#txtparishPrist").val(result.message.ParishPrist);
                $("#txtPOD").val(result.message.PlaceOfBirth);
                $("#txtPOB").val(result.message.PlaceOfBurial);
                $("#txtProfession").val(result.message.Profession);
                $("#txtfamilyReg").val(result.message.FamilyNoInParishReg);
                $("#txtParishOrigin").val(result.message.ParishDioOfOrigin);
                $("#txtConfession").val(result.message.Confession);
                $("#txtHolycom").val(result.message.HolyCommunion );
                $("#txtSick").val(result.message.AnointingOfSick);
                $("#txtDeath").val(result.message.CauseOfDeath);
            }

        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateBurial()
{
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var No = $("#txtNo").val();
    var DateOfDeath = "";
    if ($("#txtDODeath").val() != "") {
        DateOfDeath = new Date($("#txtDODeath").val());
    }
    else {
        DateOfDeath = "";
    }

    var DateOfBurial = "";
    if ($("#txtDOBurial").val() != "") {
        DateOfBurial = new Date($("#txtDOBurial").val());
    }
    else {
        DateOfBurial = "";
    }
    var Age = $("#txtAge").val();
    var Name = $("#txtName").val();
    var Sex = $("#txtSex").val();
    var FatherName = $("#txtFatherName").val();
    var MotherName = $("#txtMotherName").val();
    var PartnerName = $("#txtPartnerName").val();
    var Residence = $("#txtResidence").val();
    var Community = $("#txtCommunity").val();
    var Cemetery = $("#txtCemetery").val();
    var Minister = $("#txtMinister").val();
    var Remarks = $("#txtRemarks").val();
    var ParishPrist = $("#txtparishPrist").val();
    var PlaceOfBirth = $("#txtPOD").val();
    var PlaceOfBurial = $("#txtPOB").val();
    var Profession = $("#txtProfession").val();
    var FamilyNoInParishReg = $("#txtfamilyReg").val();
    var ParishDioOfOrigin = $("#txtParishOrigin").val();
    var Confession = $("#txtConfession").val();
    var HolyCommunion = $("#txtHolycom").val();
    var AnointingOfSick = $("#txtSick").val();
    var CauseOfDeath = $("#txtDeath").val();


    var baptismViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        Name: Name,
        Sex: Sex,
        Age: Age,
        FatherName: FatherName,
        MotherName: MotherName,
        PartnerName: PartnerName,
        Residence: Residence,
        Community: Community,
        DateOfDeath: DateOfDeath,
        DateOfBurial: DateOfBurial,
        Cemetery: Cemetery,
        Minister: Minister,
        Remarks: Remarks,
        ParishPrist: ParishPrist,
        PlaceOfBirth: PlaceOfBirth,
        PlaceOfBurial: PlaceOfBurial,
        No: No,
        Profession: Profession,
        FamilyNoInParishReg: FamilyNoInParishReg,
        ParishDioOfOrigin: ParishDioOfOrigin,
        Confession: Confession,
        HolyCommunion: HolyCommunion,
        AnointingOfSick: AnointingOfSick,
        CauseOfDeath: CauseOfDeath


    };

    $.ajax({
        type: 'POST',
        url: 'UpdateBurial',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{burialViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {

            alert(result.message);
            var baseUrl = "ViewDetails";
     
            window.location.href = baseUrl;
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });

}