function OnAddNewVocation() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var NameoftheDiocese = $("#txtNameDiocese").val();
    var NameoftheCongregation = $("#txtCongregation").val();
    var Name = $("#txtName").val();
    var Novice = $("#ddNovice").val();
    var PrefixName = $("#ddprefixName").val();

    var baptismViewModelObj = {
        ChruchName: ChruchName,
        NameoftheDiocese: NameoftheDiocese,
        NameoftheCongregation: NameoftheCongregation,
        Name: Name,
        Novice: Novice,
        PrefixName: PrefixName        
    };



    $.ajax({
        type: 'POST',
        url: 'SaveNewVocation',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{vocatonViewModel:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddVocation";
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
    if(d != null)
    {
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

function OnSearchVocationByDioCase()
{
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtDiocese").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetVocationDetailsByDiocese',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: No }),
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
                                      "<td>" + result.message[i].NameoftheDiocese + "</td>" +
                                      "<td>" + result.message[i].NameoftheCongregation + "</td>" +
                                      "<td>" + result.message[i].PrefixName + " " + result.message[i].Name + "</td>" +
                                      //"<td>" + result.message[i].Novice + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnEditVocationItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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
    else
    {
        alert("Please select atleast one Collage Name");
    }

}

function OnSearchVocationByCongregation() {
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtCongregation").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetVocationDetailsByCongregation',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: No }),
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
                                      "<td>" + result.message[i].NameoftheDiocese + "</td>" +
                                      "<td>" + result.message[i].NameoftheCongregation + "</td>" +
                                       "<td>" + result.message[i].PrefixName + " " + result.message[i].Name + "</td>" +
                                      //"<td>" + result.message[i].Novice + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnEditVocationItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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

function OnSearchVocationByName() {
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtName").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetVocationByName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: No }),
            cache: false,
            success: function (result) {

                $("#tbtbody").empty();
                var index =1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td>" + result.message[i].NameoftheDiocese + "</td>" +
                                      "<td>" + result.message[i].NameoftheCongregation + "</td>" +
                                      "<td>" + result.message[i].PrefixName + " " + result.message[i].Name + "</td>" +
                                      //"<td>" + result.message[i].Novice + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnEditVocationItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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


function OnEditVocationItem(ctr)
{
   
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditVocation?Id=" + NestId + "&C=" + $("#ddChruchName").val();
     

}

function OnCertBaptismItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "ViewCertificates?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}

function OnFamilyBaptismItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewBaptism?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}