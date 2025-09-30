//const txt1 = document.getElementById('ddChurchName');
//const btn1 = document.getElementById('btnSubmit');
//const out1 = document.getElementById('output');
//function OnNewParish() {
  //  if (Status = Active) {
   //     out1.innerHTML = txt1.value;

    //}
//}

  /*  $('.ouput').on("click", function () {
        $('#output').modal('show');
    var id = $(this).attr("data-val");
        OnNewParish (id);
});
            function OnNewParish(id) {
        $.ajax({
            url: "/PSPParish/SaveNewParish?id=" + id,
            type: "GET",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (data) {
                $("#ddChurchName").text(data[0].ChurchName);
                $("#txtAddress").text(data[0].Address);
                $("#txtContact").text(data[0].Contact);

                if (data[0].Logo == null) {
                    $("#txtLogo").text("File not available");
                    $("#txtLogo").removeAttr("href");
                }
                else {
                    $("#txtLogo").text("View"); 
                    $("#txtLogo").attr("href", "/Image/pp/" + data[0].Logo);
                }
                $("#txtCopy").text(data[0].CopyRight);
              //  $("#txtStatus").text(data[0].Status);
                $("#txtStatus").on("change", function () {
                    var chktrue = "Yes";
                    var chkfalse = "No";
                    if ($(this).is(':Active')) {
                        $("#txtStatus").val(chktrue);

                    } else if ($(this).is(':InActive')) {
                        $("#txtStatus").val(chkfalse);
 
                    }
                });


            },
            error: function (er) {
            }
        });
            }
 
*/

function OnNewParish() {
    debugger;
    var ChurchName = $("#ddChurchName").val();
    var Address = $("#txtAddress").val();
    var Contact = $("#txtContact").val();
    var EmailId = $("#txtEmail").val();
    var Logo = $("#txtLogo").val();
    var CopyRight = $("#txtCopy").val();
    var Status = $("#txtStatus").val();

    var baptismViewModelObj = {
        ChurchName: ChurchName,
        Address: Address,
        Contact: Contact,
        EmailId: EmailId,
        Logo: Logo,
        CopyRight: CopyRight,
        Status:Status
    };



    $.ajax({

        type: 'POST',
        url: '../PSPParish/SaveNewParish',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{parishViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "../PSPParish/AddParishDetails";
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

function OnSearchParishByContact() {
    debugger;
  // var ChurchName = $("#ddChurchName").val();
    var Contact = $("#txtContact1").val();
    if (Contact != "") {

        $.ajax({
            type: 'POST',
            url: '../PSPParish/GetPasrishDetailsByContact',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ Contact: Contact }),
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
                            "<td>" + result.message[i].ChurchName+"</td>"+
                            "<td>" + result.message[i].Address + "</td>" +
                            "<td>" + result.message[i].Contact + "</td>" +
                            "<td>" + result.message[i].EmailId + "</td>"+
                            "<td>" + result.message[i].Logo + "</td>" +
                            "<td>" + result.message[i].CopyRight + "</td>" +
                            "<td>" + result.message[i].Status + "</td>" +
                            "<td><a href='javascript:;' onclick='OnEditParishItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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
     //   alert("Please select atleast one Collage Name");
    //}

}

function OnSearchParishByEmail() {
    debugger;
    //var ChurchName = $("#ddChurchName").val();
    var Email = $("#txtEmail1").val();
    if (Email != "") {

        $.ajax({
            type: 'POST',
            url: '../PSPParish/GetParishDetailsByEmailId',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({  Email: Email }),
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
                            "<td>" + result.message[i].ChurchName + "</td>" +
                            "<td>" + result.message[i].Address + "</td>" +
                            "<td>" + result.message[i].Contact + "</td>" +
                            "<td>" + result.message[i].EmailId + "</td>" +
                            "<td>" + result.message[i].Logo + "</td>" +
                            "<td>" + result.message[i].CopyRight + "</td>" +
                            "<td>" + result.message[i].Status + "</td>" +
                            "<td><a href='javascript:;' onclick='OnEditParishItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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
   //     alert("Please select atleast one Collage Name");
   // }

}

function OnDeleteParishById(Id) {
    debugger;
   // var ChurchName = $("#ddChurchName").val();
    var Id = Id;

    if (confirm("Are you sure you want to delete this?")) {

        $.ajax({
            type: 'POST',
            url: '../PSPParish/DeleteParishDetailsById',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({  Id: Id }),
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
                            "<td>" + result.message[i].ChurchName + "</td>" +
                            "<td>" + result.message[i].Address + "</td>" +
                            "<td>" + result.message[i].Contact + "</td>" +
                            "<td>" + result.message[i].EmailId + "</td>" +
                            "<td>" + result.message[i].Logo + "</td>" +
                            "<td>" + result.message[i].CopyRight + "</td>" +
                            "<td>" + result.message[i].Status + "</td>" +
                            "<td><a href='javascript:;' onclick='OnEditParishItem(this)'><i class='fa fa-edit'> </i></a></td>" +
                            "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();

                }



            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
    else {
        return false;
    }

}



function OnEditParishItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditParish?Id=" + NestId + "&C=" + $("#ddChurchName").val();


}


  