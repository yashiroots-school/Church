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
    
    

});

function GetParishData( Id) {
    $.ajax({
        type: 'POST',
        url: '../PSPParish/GetFullParishDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({  Id: Id }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null) {
                $("#ddChurchName").val(result.message.ChurchName);
                $("#txtAddress").val(result.message.Address);
                $("#txtContact").val(result.message.Contact);
                $("#txtEmail").val(result.message.EmailId);
                $("#txtLogo").val(result.message.Logo);
                $("#txtCopy").val(result.message.CopyRight);
                $("#txtStatus").val(result.message.Status);
            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateParish() {
    //debugger;
    var ChurchName = $("#ddChurchName").val();
    var Address = $("#txtAddress").val();
    var Contact = $("#txtContact").val();
    var EmailId= $("#txtEmail").val();
    var  Logo= $("#txtLogo").val();
    var CopyRight = $("#txtCopy").val();
    var Status = $("#txtStaus").val();
    var baptismViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        ChurchName: ChurchName,
        Address: Address,
        Contact: Contact,
        EmailId: EmailId,
        Logo: Logo,
        CopyRight: CopyRight,
        Status: Status
    };

    $.ajax({
        type: 'POST',
        url: '../PSPParish/UpdateParish',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{parishViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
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