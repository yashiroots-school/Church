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

    //$('#tblStudent').DataTable();
    var d = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetBurialData(chruchName, d);
});

function GetBurialData(chruchName,d)
{
    debugger
    $.ajax({
        type: 'POST',
        url: 'GetBurialDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            //debugger;
            if (result != null && result.message != null ) {                    
                    $("#txtNo").html(result.message.No);
                    $("#txtName").html(result.message.Name);
                    $("#txtSex").html(result.message.Sex);
                    $("#txtAge").html(result.message.Age);
                    $("#txtDODeath").html(result.message.DateOfDeathStr);
                $("#txtDOD").html(result.message.DateOfDeathStr);
                    $("#txtDOBurial").html(result.message.DateOfBurialStr);
                    $("#txtPartnerName").html(result.message.PartnerName);
                    $("#txtFatherName").html(result.message.FatherName);
                    $("#txtMotherName").html(result.message.MotherName);
                    $("#txtResidence").html(result.message.Residence);
                    $("#txtCommunity").html(result.message.Community);
                    $("#txtCemetery").html(result.message.Cemetery);
                    $("#txtMinister").html(result.message.Minister);
                    $("#txtRemark").html(result.message.Remarks);
                    $("#txtparishPrist").html(result.message.ParishPrist);
                $("#txtPODeath").html(result.message.placeofDeath);
                    $("#txtPOB").html(result.message.PlaceOfBurial);
            }

        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

