function OnAddNewCredential() {
    debugger;
    var UserName = $("#textusername").val();
    var Password = $("#txtpassword").val();
    var NameOfTheMember = $("#txtmember").val();
    var Role = $("#txtrole").val();
    var Status = $("#ddlStatus").val();

    var baptismViewModelObj = {
        UserName: UserName,
        Password: Password,
        NameOfTheMember: NameOfTheMember,
        Role: Role,
        Status:Status

    };



    $.ajax({
        type: 'POST',
        url: '../LoginCredential/SaveNewCredentail',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{credentialViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "../LoginCredential/AddLoginCredential";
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


$(function () {
    $(".datepicker").datepicker();
    //$('#tblStudent').DataTable();
    // $('#example').DataTable();
    var d = getParameterByName("Id");
    if (d != null) {
        alert(d);
    }



});

function OnAddNewPermission() {
    debugger;
    var Role = $("#txtUserrole").val();
    var NameOfTheUser = $("#txtname").val();
    var AvailableModules= $("#txtmodule").val();
   
    var baptismViewModelObj = {
    
       
        Role: Role,
        NameOfTheUser: NameOfTheUser,
        AvailableModules: AvailableModules

    };



    $.ajax({
        type: 'POST',
        url: '/LoginCredential/SaveNewPermission',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{PermissionViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "../LoginCredential/AddLoginCredential";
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


$(function () {
    $(".datepicker").datepicker();
    //$('#tblStudent').DataTable();
    // $('#example').DataTable();
    var d = getParameterByName("Id");
    if (d != null) {
        alert(d);
    }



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

function OnSearchCredentialByMember() {
    debugger;
    var NameOfTheMember = $("#txtmember1").val();
   // var Role = $("#textrole1").val();

    if (NameOfTheMember != "") {

        $.ajax({
            type: 'POST',
            url: '../LoginCredential/GetCredentialDetailsByMember',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ NameOfTheMember: NameOfTheMember }),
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
                            "<td>" + result.message[i].UserName + "</td>" +
                            "<td>" + result.message[i].Password + "</td>" +
                            "<td>" + result.message[i].NameOfTheMember + "</td>" +
                            "<td>" + result.message[i].Role + "</td>" +
                            "<td>" + result.message[i].Status + "</td>" +
                            "<td><a href='javascript:;' onclick='OnEditCredentailItem(this)'><i class='fa fa-edit'> </i></a></td>" +
                            "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);

                }



            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
   // else {
       // alert("Please select atleast one Collage Name");
   // }

}

function OnSearchCredentialByStatus() {
    //  var Role = $("#txtrole").val();
    debugger;
    var Status = $("#txtstatus1").val();
    if (Status != "") {

        $.ajax({
            type: 'POST',
            url: '../LoginCredential/GetCrdentialByStatus',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ Status: Status }),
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
                            "<td>" + result.message[i].UserName + "</td>" +
                            "<td>" + result.message[i].Password + "</td>" +
                            "<td>" + result.message[i].NameOfTheMember + "</td>" +
                            "<td>" + result.message[i].Role + "</td>" +
                            "<td>" + result.message[i].Status + "</td>" +
                            "<td><a href='javascript:;' onclick='OnEditCredentail(this)'><i class='fa fa-edit'> </i></a></td>" +
                            "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);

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


function OnEditCredntialItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditCredentail?Id=" + NestId + "&C=" + $("#ddChruchName").val();
}

