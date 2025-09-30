
function OnLoginButton(event) {
    event.preventDefault();
    console.log("Login button clicked");

    var userName = $("#txtUserName").val();
    var password = $("#txtPassword").val();
    var chruchName = "1";

    if (userName != "" && password != "") {
        $.ajax({
            type: 'POST',
            url: 'PSP/ValdiateUser',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf-8',
            data: JSON.stringify({ userName: userName, password: password, chruchName: chruchName }),
            success: function (result) {
                var v = parseInt(result.message);
                if (v > 0) {
                    window.location.href = "PSP/Dashboard";
                } else {
                    alert("Please validate username and password.");
                }
            },
            error: function (xhr, ajaxOptions, thrownError) {
                console.error(thrownError);
                alert("Error during login attempt.");
            }
        });
    } else {
        alert("Please provide both username and password.");
    }
}



//function OnLoginButton() {
    
//    var userName = $("#txtUserName").val();
//    var password = $("#txtPassword").val();
//    var chruchName="1";
//    if (userName != "" && password != "") {
//        $.ajax({
//            type: 'POST',
//            url: 'PSP/ValdiateUser',
//            dataType: 'json',
//            cache: false,
//            contentType: 'application/json; charset=utf­8',
//            data: JSON.stringify({ userName: userName, password: password, chruchName: chruchName }),
//            cache: false,
//            success: function (result) {
//                var v = parseInt(result.message);
//                if (v > 0)
//                {
//                    var baseUrl = "PSP/Dashboard";
//                    window.location.href = baseUrl;

//                }
//                else
//                {
//                    alert("Plese Validate User Name and Password.")
//                    return false;
//                }
//            },
//            error: function (xhr, ajaxOptions, thrownError) {
//                // debugger;
//                alert(thrownError);
//                return false;
//            }
//        });
//    }
//    else {
//        alert("Please Provide UserName & Password");
//        return false;
//    }
//}