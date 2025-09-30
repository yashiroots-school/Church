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
                    
                $("#ddChruchName").html(result.message.ChruchName);
                $("#ddCommunity").html(result.message.CommunityName);
                $("#txtName").html(result.message.Name);
                $("#txtSurName").html(result.message.Surname);
                $("#txtFromYr").html(result.message.FromYearStr);
                $("#txtToYear").html(result.message.ToYearStr);
                $("#txtPhoneNo").html(result.message.Phoneno);
                $("#txtMailId").html(result.message.Mailid);
                $("#txtDesignation").html(result.message.Designation);                  
                $("#txtMemberID").html(result.message.MemberID);
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}
