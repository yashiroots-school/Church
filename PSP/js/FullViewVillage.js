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
    GetVillageDetails(chruchName, d);
    
});

function GetVillageDetails(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetFullVillageDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                    
                $("#ddChruchName").html(result.message.ChruchName);
                $("#ddVillageName").html(result.message.VillageName);
                $("#txtMName").html(result.message.MotherName);
                $("#txtIDNo").html(result.message.Idno);
                $("#txtCat").html(result.message.CatGroup);
                $("#txtSex").html(result.message.Sex);
                $("#txtNoMaleChild").html(result.message.NoofMaleChildren);
                $("#txtHOF").html(result.message.Headoffamilyname);
                $("#txtNoFemaleChild").html(result.message.NoofFemaleChildren);
                $("#txtFname").html(result.message.FatherName);
                $("#txtOtherMember").html(result.message.OtherMembers);                          

            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}