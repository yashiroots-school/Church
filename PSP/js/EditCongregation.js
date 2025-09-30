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
    GetCongregationData(chruchName, d);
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

function GetCongregationData(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetCongregationDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                $("#ddComunity").val(result.message.CommunityName);
                $("#ddPrefix").val(result.message.PrefixName);
                $("#txtName").val(result.message.Name);
                $("#txtPhoneNo").val(result.message.PhoneNo);
            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateCongregation()
{
    //debugger;
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var CommunityName = $("#ddComunity").val();
    var PrefixName = $("#ddPrefix").val();
    var Name = $("#txtName").val();
    var PhoneNo = $("#txtPhoneNo").val();

    var baptismViewModelObj = {
        Id:parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        CommunityName: CommunityName,
        PrefixName: PrefixName,
        Name: Name,
        PhoneNo: PhoneNo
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