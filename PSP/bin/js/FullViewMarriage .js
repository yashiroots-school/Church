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
   

});

function GetMarriageDetailsData(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetmarriageDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                    
                $("#ddChruchName").html(result.message.ChruchName);
                $("#txtMarriageParish").html(result.message.Marriageheldattheparishof);
                $("#txtRegNo").html(result.message.RegisterNo);
                $("#txtDOM").html(result.message.DateofmarriageStr);
                $("#txtPOM").html(result.message.Placeofmarriage);
                $("#txtBGN").html(result.message.BridegroomName);
                $("#txtBGSurName").html(result.message.Surname);
                $("#txtBN").html(result.message.BSurname);
                $("#txtBSurName").html(result.message.BrideName);
                $("#txtBDFSN").html(result.message.BridegroomFatherSurName);
                $("#txtBDFN").html(result.message.BridegroomFatherName);
                $("#txtBGMSN").html(result.message.BridegroomMotherSurName);
                $("#txtBGMN").html(result.message.BridegroomMotherName);
                $("#txtBFSN").html(result.message.BrideFatherSurName);
                $("#txtBFN").html(result.message.BrideFatherName);
                $("#txtBMSN").html(result.message.BrideMotherSurName);
                $("#txtBMN").html(result.message.BrideMotherName);
                $("#txtBGA").html(result.message.BridegroomDOBAge);
                $("#txtBA").html(result.message.BridegDOBAge);
                $("#txtBGR").html(result.message.BridegroomReligion);
                $("#txtBR").html(result.message.BrideReligion);
                $("#txtBGNationality").html(result.message.BridegroomNationality);
                $("#txtBNationality").html(result.message.BrideNationality);
                $("#txtBGDo").html(result.message.BridegroomDomicile);
                $("#txtBDo").html(result.message.BrideDomicile);
                $("#txtBGO").html(result.message.BridegroomOccupation);
                $("#txtBO").html(result.message.BrideOccupation);
                $("#txtWitnessname1").html(result.message.WitnessName1);
                $("#txtWitnesssr1").html(result.message.WitnessSurName1);
                $("#txtWitnessDo1").html(result.message.WitnessDomicile1);
                $("#txtWitnessname2").html(result.message.WitnessName2);
                $("#txtWitnesssr2").html(result.message.WitnessSurName2);
                $("#txtWitnessDo2").html(result.message.WitnessDomicile2);
                $("#txtMinister").html(result.message.Minister);
                $("#txtRemarks").html(result.message.Remarks);
               
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}
