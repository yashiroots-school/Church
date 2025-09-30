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
   
    GetSettingDetails( d);
    $("#id").val()
   

});

function GetSettingData(chruchName, d) {
    $.ajax({
        type: 'POST',
        url: '../Setting/GetFullSettingDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null) {
                $("#UserR").val(result.message.UserRole);
                $("#UStatus").val(result.message.Status);
              
            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateSetting() {
    //debugger;
    var UserRole = $("#UserR").val();
    var Status = $("#UStatus").val();
    

    var SettingViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        UserRole: UserRole,
        Status: Status
       
    };

    $.ajax({
        type: 'POST',
        url: '../Setting/UpdateSetting',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{UserInfo:" + JSON.stringify(SettingViewModelObj) + "}",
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