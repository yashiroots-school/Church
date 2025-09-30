function OnAddNewVillage() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var VillageName = $("#ddVillageName").val();
    var MotherName = $("#txtMName").val();
    var Idno = $("#txtIDNo").val();
    var Sex = $('input[name=optradioSex]:checked').parent().text();;
    var CatGroup = $('input[name=optradio]:checked').parent().text();;
    var NoofMaleChildren = $("#txtNoMaleChild").val();
    var Headoffamilyname = $("#txtHOF").val();
    var NoofFemaleChildren = $("#txtNoFemaleChild").val();
    var FatherName = $("#txtFname").val();
    var OtherMembers = $("#txtOtherMember").val();
    

    var baptismViewModelObj = {
        ChruchName: ChruchName,
        VillageName: VillageName,
        MotherName: MotherName,
        Idno: Idno,
        Sex: Sex,
        CatGroup: CatGroup,
        NoofMaleChildren: NoofMaleChildren,
        Headoffamilyname: Headoffamilyname,
        NoofFemaleChildren: NoofFemaleChildren,
        FatherName: FatherName,
        OtherMembers: OtherMembers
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

function OnSearchByVillageName() {
    var chruchName = $("#ddChruchName").val();
    var No = $("#txtVillageName").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetVillageDetailsByName',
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
                                      "<td style='display:none'>" + result.message[i].Id + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnVillageFullViewItem(this)'>" + result.message[i].VillageName + "</a></td>" +
                                      "<td>" + result.message[i].Idno + "</td>" +
                                      "<td>" + result.message[i].Headoffamilyname + "</td>" +                              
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


function OnSearchByVillageID() {
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtVillageID").val();
    if (chruchName != "") {
        $.ajax({
            type: 'POST',
            url: 'GetVillageDetailsByIdNo',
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
                            "<td style='display:none'>" + result.message[i].Id + "</td>" +
                            "<td>" + index + "</td>" +
                            "<td><a href='javascript:;' onclick='OnVillageFullViewItem(this)'>" + result.message[i].VillageName + "</a></td>" +
                            "<td>" + result.message[i].Idno + "</td>" +
                            "<td>" + result.message[i].Headoffamilyname + "</td>" +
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
    window.location.href = "EditVillage?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}

function OnVillageFullViewItem(ctr) {
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewVillage?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}

function OnDeleteChurchById(id) {
    debugger;
    var chruchName = $("#ddChruchName").val();
    var Id = id;

    if (confirm("Are you sure you want to delete this?")) {

        $.ajax({
            type: 'POST',
            url: 'DeleteVillageByID',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, id: Id }),
            cache: false,
            success: function (result) {

                $("#tbtbody").empty();
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                            "<td style='display:none'>" + result.message[i].Id + "</td>" +
                            "<td>" + index + "</td>" +
                            "<td><a href='javascript:;' onclick='OnVillageFullViewItem(this)'>" + result.message[i].VillageName + "</a></td>" +
                            "<td>" + result.message[i].Idno + "</td>" +
                            "<td>" + result.message[i].Headoffamilyname + "</td>" +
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
        return false;
    }
}