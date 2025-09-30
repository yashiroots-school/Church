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
    $(".datepicker").datepicker(
        {
            dateFormat: 'dd/mm/yy'
        }
    );
    //$('#tblStudent').DataTable();
    var d = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetVillageDetails(chruchName, d);
    $("#ddChruchName").val()
    switch (chruchName) {
        case "1":
            $("#ddChruchName").val("ST.DOMINIC SAVIO");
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

function GetVillageDetails(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetConfirmationDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                    
                $("#txtName").val(result.message.Name);
                $("#txtSurName").val(result.message.Surname);
                $("#txtSex").val(result.message.gender);
                $("#txtFName").val(result.message.FatherName);
                $("#txtMName").val(result.message.MotherName);
                $("#txtDOB").val(result.message.DateofBaptismStr);
                $("#txtPOB").val(result.message.PlaceofBaptism);
                $("#txtResidence").val(result.message.Residence);
                $("#txtGodFather").val(result.message.GodFather);
                $("#txtGODMother").val(result.message.GodMother);
                $("#txtDOC").val(result.message.DateofConfirmationStr);
                $("#txtPOC").val(result.message.PlaceofConfirmation);
                $("#txtMOC").val(result.message.MinisterofConfirmation);
                $("#txtNo").val(result.message.No);

            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateConfirmation()
{
    debugger;
    var churchName = '1';
    //var ChruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    var DateofBaptism = "";
    if ($("#txtDOB").val() != "") {
        DateofBaptism = new Date($("#txtDOB").val());
    }
    else {
        DateofBaptism = "";
    }

    var DateofConfirmation = "";
    if ($("#txtDOC").val() != "") {
        DateofConfirmation = new Date($("#txtDOC").val());
    }
    else {
        DateofConfirmation = "";
    }
    var Surname = $("#txtSurName").val();
    var gender = $("#txtSex").val();
    var FatherName = $("#txtFName").val();
    var MotherName = $("#txtMName").val();
    var PlaceofBaptism = $("#txtPOB").val();
    var Residence = $("#txtResidence").val();
    var GodFather = $("#txtGodFather").val();
    var GodMother = $("#txtGODMother").val();
    var PlaceofConfirmation = $("#txtPOC").val();
    var MinisterofConfirmation = $("#txtMOC").val();
    var No = $("#txtNo").val();
    //churchName: document.getElementById('ddChurchName') ? document.getElementById('ddChurchName').value : '' 
    var holyCommunionmViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        ChruchName: churchName,
        Name: Name,
        Surname: Surname,
        gender : gender,
        FatherName: FatherName,
        MotherName: MotherName,
        DateofBaptism: DateofBaptism,
        PlaceofBaptism: PlaceofBaptism,
        Residence: Residence,
        GodFather: GodFather,
        GodMother: GodMother,
        DateofConfirmation: DateofConfirmation,
        PlaceofConfirmation: PlaceofConfirmation,
        MinisterofConfirmation: MinisterofConfirmation,
        No:No
    };



    $.ajax({
        type: 'POST',
        url: 'UpdateConfirmation',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{villageInfo:" + JSON.stringify(holyCommunionmViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddConfirmation";
            // Now append your query string variables to baseUrl
            // Ex : baseUrl=baseUrl+"?searchString=testing"; 
            window.location.href = baseUrl;
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });

}