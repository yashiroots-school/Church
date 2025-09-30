function OnAddNewVillage() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var VillageName = $("#txtVillage").val();   
    var ChapelName = $("#txtAge").val();
    var Year = $("#txtName").val();
    var Capacity = $("#txtSex").val();
    var Historyofthechapel = $("#txtFatherName").val();
    
    

    var baptismViewModelObj = {
        ChruchName: ChruchName,
        VillageName: VillageName,
        ChapelName: ChapelName,
        Year: Year,
        Capacity: Capacity,
        Historyofthechapel: Historyofthechapel
    };



    $.ajax({
        type: 'POST',
        url: 'SaveNewVillage',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{villageInfo:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddVillage";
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
    //var d = getParameterByName("Id");
    //if(d != null)
    //{
    //    alert(d);
    //}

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

function OnSearchChurchByNo() {
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtNo").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetChruchDetailsByNo',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, No: No }),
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
                                      "<td>" + result.message[i].Name + "</td>" +
                                      "<td>" + result.message[i].DateOfDeath + "</td>" +
                                      "<td>" + result.message[i].DateOfBurial + "</td>" +
                                      "<td>" + result.message[i].Sex + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertBurialItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBurialItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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
        alert("Please select atleast one Collage Name");
    }

}


function OnSearchChurchByName() {
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    if (chruchName != "") {
        $.ajax({
            type: 'POST',
            url: 'GetChruchDetailsByName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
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
                                      "<td>" + result.message[i].Name + "</td>" +
                                      "<td>" + result.message[i].DateOfDeath + "</td>" +
                                      "<td>" + result.message[i].DateOfBurial + "</td>" +
                                      "<td>" + result.message[i].Sex + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnCertBurialItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBurialItem(this)'><i class='fa fa-edit'> </i></a></td>" +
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
        alert("Please select atleast one Collage Name");
    }
}


function OnEditBurialItem(ctr)
{
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditBurial?Id=" + NestId + "&C=" + $("#ddChruchName").val();    

}

function OnCertBurialItem(ctr) {
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "ViewCertificates?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}