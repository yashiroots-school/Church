function OnAdd()
{
    debugger;
    var DateOfBetrothal = "";
    if ($("#txtDoBetrothal").val() != "") {
        DateOfBetrothal = new Date($("#txtDoBetrothal").val());
    }
    else {
        DateOfBetrothal = "";
    }


    var BGbaptismName = $("#txtBGBN").val();
    var BGSurname = $("#txtBGSurname").val();
    var BGAddress = $("#txtBGAdd").val();
    var BGParish = $("#txtBGParish").val();
    var BGSuiChurch = $("#txtBGSC").val();

    var BGFather = $("#txtBGFN").val();
    var BGMother = $("#txtBGMN").val();
    var BGParishDio = $("#txtBGPDio").val(); 
    var BGDOBirth = "";
    if ($("#txtBGDOB").val() != "") {
        BGDOBirth = new Date($("#txtBGDOB").val());
    }
    else {
        BGDOBirth = "";
    }

    var BGDOBaptism = "";
    if ($("#txtBGDOBaptism").val() != "")
    {
        BGDOBaptism = new Date($("#txtBGDOBaptism").val());
    }
    else {
        BGDOBaptism = "";
    }

    var BGPlaceOfBaptism = $("#txtBGPOB").val();
    var BBaptismName = $("#txtBBN").val();
    var BSurname = $("#txtBSurname").val();
    var BAddress = $("#txtBAdd").val();
    var BParish = $("#txtBParish").val();
    var BSuriChruch = $("#txtBSC").val();
    var BFather = $("#txtBFN").val();
    var BMother = $("#txtBMN").val(); 
    var BParishDio = $("#txtBPDio").val();
    var BDOBrith = "";
    if ($("#txtBDOB").val() != "") {
        BDOBrith = new Date($("#txtBDOB").val());
    }
    else { 
        BDOBrith = "";
    }

    var BDOBaptism = "";
    if ($("#txtBDOBaptism").val() != "") {
        BDOBaptism = new Date($("#txtBDOBaptism").val());
    }
    else {
        BDOBaptism= "";
    }

    var BPlaceOfBaptism = $("#txtBPOB").val();
    var SignOfBrideGroom = $("#txtSignOfBG").val();
    var SignOfBride = $("#txtSignOfB").val();
    var Minister = $("#txtMinister").val();
    var W1Name = $("#txtW1N").val();
    var W1Parish = $("#txtW1P").val();
    var W1Sign = $("#txtW1S").val();
    var W2Name = $("#txtW2N").val();
    var W2Parish = $("#txtW2P").val(); 
    var W2Sign = $("#txtW2S").val();
    var DOBanns = "";
    if ($("#txtDbanns").val() != "") {
        DOBanns = new Date($("#txtDbanns").val());
    }
    else {
        DOBanns = "";
    }

    var DOMarriage = "";
    if ($("#txtDOM").val() != "") {
        DOMarriage = new Date($("#txtDOM").val());
    }
    else {
        DOMarriage = "";
    }

    var PlaceOfMarriage = $("#txtPOM").val();
    var PermissionObtined = $("#txDPO").val();
    var NameAndSignOfPriest = $("#txtSOP").val();
    var Remarks = $("#txtRemark").val();

   
    var BetrothalViewModelObj =
    {
     DateOfBetrothal= DateOfBetrothal,
    BGbaptismName =BGbaptismName,
    BGSurname =BGSurname,
    BGAddress =BGAddress,
    BGParish=BGParish,
    BGSuiChurch =BGSuiChurch,
    BGFather =BGFather,
    BGMother =BGMother,
    BGParishDio =BGParishDio,
    BGDOBirth =BGDOBirth,
    BGDOBaptism =BGDOBaptism,
    BGPlaceOfBaptism =BGPlaceOfBaptism,
    BBaptismName =BBaptismName,
    BSurname = BSurname,
        BAddress =BAddress,
    BParish =BParish,
    BSuriChruch =BSuriChruch,
    BFather =BFather,
    BMother =BMother,
    BParishDio =BParishDio,
    BDOBrith =BDOBrith,
    BDOBaptism =BDOBaptism,
    BPlaceOfBaptism=BPlaceOfBaptism,
    SignOfBrideGroom =SignOfBrideGroom,
    SignOfBride =SignOfBride,
    Minister =Minister,
    W1Name=W1Name,
    W1Parish =W1Parish,
    W1Sign =W1Sign,
    W2Name=W2Name,
    W2Parish= W2Parish,
        W2Sign =W2Sign,
    DOBanns = DOBanns,
        DOMarriage =DOMarriage,
    PlaceOfMarriage=PlaceOfMarriage,
    PermissionObtined=PermissionObtined,
    NameAndSignOfPriest =NameAndSignOfPriest,
    Remarks =Remarks


        };



    $.ajax(
        {
        type: 'POST',
        url: '../PSPBetrothal/SaveNewBetrothal',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{BetrothalViewModel:" + JSON.stringify(BetrothalViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "../PSPBetrothal/AddBetrothal";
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


$(function ()
{ 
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

function OnSearchByBrideGroomBaptismalName()
{
   // var chruchName = $("#ddChruchName").val();
    var Name = $("#txtBGBN").val();
    if (chruchName != "")
    {

        $.ajax({
            type: 'POST',
            url: 'GetBetrothalDetailsByBGBaptismName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({  Name: Name }),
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
                            "<td><a href='javascript:;' onclick='OnFullViewMarriageItem(this)'>" + result.message[i].BGbaptismName + "</a></td>" +
                            "<td>" + result.message[i].BBaptismName + "</td>" +
                            "<td>" + result.message[i].PlaceOfMarriage + "</td>" +
                            "<td>" + result.message[i].Remarks + "</td>" +
                            "<td><a href='javascript:;' onclick='OnCertMarriageItem(this)'>View Certificate</a></td>" +
                            "<td><a href='javascript:;' onclick='OnEditMarriageItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteBetrothalById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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

function OnSearchByBrideBaptismalName()
{
//var chruchName = $("#ddChruchName").val();
    var Name = $("#txtBBN").val();
    if (chruchName != "") {

        $.ajax(
            {
            type: 'POST',
            url: 'GetBetrothalDetailsByBBaptismName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({  Name: Name }),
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
                            "<td><a href='javascript:;' onclick='OnFullViewBetrothalItem(this)'>" + result.message[i].BGbaptismName + "</a></td>" +
                            "<td>" + result.message[i].BBaptismName + "</td>" +
                            "<td>" + result.message[i].PlaceOfMarriage + "</td>" +
                            "<td>" + result.message[i].Remarks + "</td>" +
                            "<td><a href='javascript:;' onclick='OnCertMarriageItem(this)'>View Certificate</a></td>" +
                            "<td><a href='javascript:;' onclick='OnEditBetrothalItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteBetrothalById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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

function OnEditBetrothalItem(ctr)
{
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditBetrothal?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}

function OnCertMarriageItem(ctr)
{
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "ViewCertificates?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}

function OnFullViewBetrothalItem(ctr)
{
    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewBetrothal?Id=" + NestId + "&C=" + $("#ddChruchName").val();

}

function OnDeleteBetrothalById(id)
{
    debugger;
    var chruchName = $("#ddChruchName").val();
    var Id = id;

    if (confirm("Are you sure you want to delete this?"))
    {

        $.ajax(
            {
            type: 'POST',
            url: 'DeleteBetrothalById',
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
                            "<td style='display:none'>" + result.message[i].ID + "</td>" +
                            "<td>" + index + "</td>" +
                            "<td><a href='javascript:;' onclick='OnFullViewBetrothalItem(this)'>" + result.message[i].BGbaptismName + "</a></td>" +
                            "<td>" + result.message[i].BBaptismName + "</td>" +
                            "<td>" + result.message[i].PlaceOfMarriage + "</td>" +
                            "<td>" + result.message[i].Remarks + "</td>" +
                            "<td><a href='javascript:;' onclick='OnCertMarriageItem(this)'>View Certificate</a></td>" +
                            "<td><a href='javascript:;' onclick='OnEditBetrothalItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteBetrothalById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
                            "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                }



            },
                error: function (xhr, ajaxOptions, thrownError)
                {
                // debugger;
                alert(thrownError);
            }
        });

    }
    else {
        return false;
    }
}