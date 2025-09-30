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
    //$('#tblStudent').DataTable();
    var d = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetVocationData(chruchName, d);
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

function GetVocationData(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetFullVillageDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                $("#txtNameDiocese").val(result.message.ChruchName);
                $("#txtNameDiocese").val(result.message.NameoftheDiocese);
                $("#txtCongregation").val(result.message.NameoftheCongregation);
                $("#ddprefixName").val(result.message.PrefixName);
                $("#txtName").val(result.message.Name);
                $("#ddNovice").val(result.message.Novice);
            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateVocation()
{
    //debugger;
    var ChruchName = $("#ddChruchName").val();
    var NameoftheDiocese = $("#txtNameDiocese").val();
    var NameoftheCongregation = $("#txtCongregation").val();
    var Name = $("#txtName").val();
    var Novice = $("#ddNovice").val();
    var PrefixName = $("#ddprefixName").val();

    var baptismViewModelObj = {
        ID:parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        NameoftheDiocese: NameoftheDiocese,
        NameoftheCongregation: NameoftheCongregation,
        Name: Name,
        Novice: Novice,
        PrefixName: PrefixName
    };

    $.ajax({
        type: 'POST',
        url: 'UpdateVocation',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{villageInfo:" + JSON.stringify(baptismViewModelObj) + "}",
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