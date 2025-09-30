function OnAddNewSetting() {
    debugger;

    var UserRole = $("#UserR").val();
    var Status = $("#UStatus").val();


    var settingViewModelObj = {
        UserRole: UserRole,
        Status: Status

    };



    $.ajax({
        type: 'POST',
        url: '../Setting/SaveNewSetting',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{settingViewModel:" + JSON.stringify(settingViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert("test" + result.message);
            var baseUrl = "AddSetting";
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



function OnSearchSettingByUserRole() {
    debugger;
    // var chruchName = $("#ddChruchName").val();

    var UserRole = $("#txtuserrole").val();

    if (UserRole != "") {

        $.ajax({
            type: 'POST',
            url: '../Setting/GetSettingByUserRole',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ UserRole: UserRole }),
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
                            "<td>" + result.message[i].UserRole + "</td>" +
                            "<td>" + result.message[i].Status + "</td>" +
                            //"<td>" + result.message[i].Novice + "</td>" +
                            "<td><a href='javascript:;' onclick='OnEditSettingItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteSettingById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +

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
    // else {
    //     alert("Please select atleast one Collage Name");
    // }

}




function OnEditSettingItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "EditSetting?Id=" + NestId + "&d=" + $("#id").val();


}



function OnFullSettingItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewSetting?Id=" + NestId + "&d=" + $("#id").val();


}

function OnDeleteSettingById(id) {
    debugger;
    // var chruchName = $("#ddChruchName").val();
    var Id = id;

    if (confirm("Are you sure you want to delete this?")) {

        $.ajax({
            type: 'POST',
            url: 'DeleteMarriageById',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ id: Id }),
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
                            "<td><a href='javascript:;' onclick='OnFullViewMarriageItem(this)'>" + result.message[i].BridegroomName + "</a></td>" +
                            "<td>" + result.message[i].BrideName + "</td>" +
                            "<td>" + result.message[i].Dateofmarriage + "</td>" +
                            "<td>" + result.message[i].Placeofmarriage + "</td>" +
                            "<td><a href='javascript:;' onclick='OnCertMarriageItem(this)'>View Certificate</a></td>" +
                            "<td><a href='javascript:;' onclick='OnEditMarriageItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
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
    //else {
    // return false;
    //}
}
