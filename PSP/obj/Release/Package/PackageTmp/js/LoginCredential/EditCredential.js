function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}


(function () {
    $(".datepicker").datepicker();
    //$('#tblStudent').DataTable();
    var d = getParameterByName("ID");



});

function GetCredentialData(ID) {
    $.ajax({
        type: 'POST',
        url: '../LoginCredential/GetCredentialDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({  ID: ID }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null) {
                $("#txtusername").val(result.message.UserName);
                $("#txtpassword").val(result.message.Password);
                $("#txtmember").val(result.message.NameOfTheMember);
                $("#txtrole").val(result.message.Role);
                $("#txtstatus").val(result.message.Status);
               
            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateCredential() {
    debugger;
    var UserName = $("#txtusername").val();
    var Password = $("#txtpassword").val();
    var NameOfTheMember = $("#txtmember").val();
    var Role = $("#textrole").val();
    var Status = $("#txtstatus").val();

    var baptismViewModelObj = {
        UserName: UserName,
        Password: Password,
        NameOfTheMemeber: NameOfTheMember,
        Role: Role,
        Status: Status

    };
    $.ajax({
        type: 'POST',
        url: '../LoginCredential/UpdateCredential',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{credentialViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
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