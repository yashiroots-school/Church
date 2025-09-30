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
    GetCommunityDetailsData(chruchName, d);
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

function GetCommunityDetailsData(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetCommunityDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                    
                $("#ddChruchName").val(result.message.ChruchName);
                $("#ddCommunity").val(result.message.CommunityName);
                $("#txtName").val(result.message.Name);
                $("#txtSurName").val(result.message.Surname);
                $("#txtFromYr").val(result.message.FromYearStr);
                $("#txtToYear").val(result.message.ToYearStr);
                $("#txtPhoneNo").val(result.message.Phoneno);
                $("#txtMailId").val(result.message.Mailid);
                $("#txtDesignation").val(result.message.Designation);                  
                $("#txtMemberID").val(result.message.MemberID);
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}


function OnUpdateCommunity() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var CommunityName = $("#ddCommunity").val();
    var FromYear = "";
    if ($("#txtFromYr").val() != "") {
        FromYear = new Date($("#txtFromYr").val());
    }
    else {
        FromYear = "";
    }
     
    var ToYear = "";
    if ($("#txtToYear").val() != "") {
        ToYear = new Date($("#txtToYear").val());
    }
    else {
        ToYear = "";
    }
    var Name = $("#txtName").val();
    var Surname = $("#txtSurName").val();
    var Phoneno = $("#txtPhoneNo").val();
    var Designation = $("#txtDesignation").val();
    var Mailid = $("#txtMailId").val();
    var MemberID = $("#txtMemberID").val();
   

    var holyCommunionmViewModelObj = {
        ID: parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        CommunityName: CommunityName,
        MemberID: MemberID,
        Name: Name,
        Surname: Surname,
        FromYear: FromYear,
        ToYear: ToYear,
        Phoneno: Phoneno,
        Mailid: Mailid,
        Designation: Designation
    };



    $.ajax({
        type: 'POST',
        url: 'UpdateCommunity',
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
}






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
}