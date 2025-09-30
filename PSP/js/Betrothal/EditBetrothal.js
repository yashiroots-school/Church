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
    var chruchName = getParameterByName("C");
    GetMarriageDetailsData(chruchName, d);
    $("#ddChruchName").val()
    switch (chruchName) {
        case "1":
            $("#ddChruchName").val("ST.DOMINIC SAVIO");
            break;
        case "2":
            $("#ddChruchName").val("Chruch2");
            break;
        case "3":
            $("#ddChruchName").val("Chruch3");
            break;
        case "4":
            $("#ddChruchName").val("Chruch4");
            break;
        case "5":
            $("#ddChruchName").val("Chruch5");
            break;

    }

});

function GetBetrothalDetailsData(chruchName, d) {
    $.ajax({
        type: 'POST',
        url: 'GetBetrothalDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null) {

                $("#txtDoBetrothal").val(result.message.DateOfBetrothal);
                $("#txtBGBN").val(result.message.BGbaptismName);
                $("#txtBGSurname").val(result.message.BGSurname);
                $("#txtBGAdd").val(result.message.BGAddress);
                $("#txtBGParish").val(result.message.BGParish);
                $("#txtBGSC").val(result.message.BGSuiChurch);
                $("#txtBGFN").val(result.message.BGFather);
                $("#txtBGMN").val(result.message.BGMother);
                $("#txtBGPDio").val(result.message.BGParishDio);
                $("#txtBGDOB").val(result.message.BGDOBirth);
                $("#txtBGDOBaptism").val(result.message.BGDOBaptism);
                $("#txtBGPOB").val(result.message.BGPlaceOfBaptism);
                $("#txtBBN").val(result.message.BBaptismName);
                $("#txtBSurname").val(result.message.BSurname);
                $("#txtBAdd").val(result.message.BAddress);
                $("#txtBParish").val(result.message.BParish);
                $("#txtBSC").val(result.message.BSuriChruch);
                $("#txtBFN").val(result.message.BFather);
                $("#txtBMN").val(result.message.BMother);
                $("#txtBPDio").val(result.message.BParishDio);
                $("#txtBDOB").val(result.message.BDOBrith);
                $("#txtBDOBaptism").val(result.message.BDOBaptism);
                $("#txtBPOB").val(result.message.BPlaceOfBaptism);
                $("#txtSignOfBG").val(result.message.SignOfBrideGroom);
                $("#txtSignOfB").val(result.message.SignOfBride);
                $("#txtMinister").val(result.message.Minister);
                $("#txtW1N").val(result.message.W1Name);
                $("#txtW1P").val(result.message.W1Parish);


                $("#txtW1S").val(result.message.W1Sign);


                $("#txtW2N").val(result.message.W2Name);


                $("#txtW2P").val(result.message.W2Parish);


                $("#txtW2S").val(result.message.W2Sign);


                $("#txtDbanns").val(result.message.DOBanns);


                $("#txtDOM").val(result.message.DOMarriage);


                $("#txtPOM").val(result.message.PlaceOfMarriage);


                $("#txDPO").val(result.message.PermissionObtined);


                $("#txtSOP").val(result.message.NameAndSignOfPriest);
                $("#txtRemark").val(result.message.Remarks);







            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}


function OnUpdateBetrothal() {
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
    if ($("#txtBGDOBaptism").val() != "") {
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
        BDOBaptism = "";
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


    var BetrothalViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        DateOfBetrothal=DateOfBetrothal,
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



    $.ajax({
        type: 'POST',
        url: 'UpdateMarriage',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{BetrothalViewModel:" + JSON.stringify(BetrothalViewModelObj) + "}",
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





/*
function OnAddNewHolyCommunion() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    var DateoffirstCommunion = "";
    if ($("#txtDateFC").val() != "") {
        DateoffirstCommunion = new Date($("#txtDateFC").val());
    }
    else {
        DateoffirstCommunion = "";
    }
    var SurName = $("#txtSurName").val();
    var PlaceoffirstCommunion = $("#txtPlaceFC").val();
    var NameSurnameoffather = $("#txtFatherName").val();
    var NameSurnamofMother = $("#txtMotherName").val();
    var Residence = $("#txtResidence").val();
    var Minister = $("#txtMinister").val();
    var Remark = $("#txtRemark").val();


    var holyCommunionmViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        Name: Name,
        DateoffirstCommunion: DateoffirstCommunion,
        SurName: SurName,
        PlaceoffirstCommunion: PlaceoffirstCommunion,
        NameSurnameoffather: NameSurnameoffather,
        NameSurnamofMother: NameSurnamofMother,
        Residence: Residence,
        Minister: Minister,
        Remark: Remark
    };



    $.ajax({
        type: 'POST',
        url: 'UpdateHolyCommunion',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{holyCommunionmViewModel:" + JSON.stringify(holyCommunionmViewModelObj) + "}",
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
}*/