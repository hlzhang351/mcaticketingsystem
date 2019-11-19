$(document).ready(function () {

    if ($("#usersTarget").val() != "None") {
        $("#wrapper").show();
        DisplayRoles();
    }
    else {
        $("#wrapper").hide();
    }

    $("#usersTarget").on("change", function () {
        if ($("#usersTarget").val() != "None") {
            $("#wrapper").show();
            DisplayRoles();
        }
        else {
            $("#wrapper").hide();
        }
    });
});

//function DisplayRoles() {
//    var inputUrl = "GetCurrentRoles";
//    var checkBoxName = "currentRoles";
//    var rolesTarget = "#currentRolesTarget";
//    GetRolesForUser(inputUrl, checkBoxName, rolesTarget);

//    inputUrl = "GetAvailableRoles";
//    checkBoxName = "availableRoles";
//    rolesTarget = "#availableRolesTarget";
//    GetRolesForUser(inputUrl, checkBoxName, rolesTarget);
//}

//function GetRolesForUser(dataUrl, checkBoxName, rolesTarget) {
//    var listRoles = $(rolesTarget);
//    var usersTarget = $("#usersTarget").val();
//    var appendString;
//    $.ajax(
//        {
//            url: dataUrl,
//            type: "GET",
//            dataType: "json",
//            data: { id: usersTarget },
//            success: function (data) {
//                listRoles.empty();
//                $.each(data, function () {
//                    appendString = '<input type="checkbox" ';
//                    appendString += ' name = "';
//                    appendString += checkBoxName;
//                    appendString += '" ';
//                    appendString += ' value = "';
//                    appendString += this.Name;
//                    appendString += '" >';
//                    appendString += this.Name;
//                    appendString += '<br/>'
//                    //alert(appendString);
//                    listRoles.append(appendString);
//                });
//            },
//            error: function () {
//                alert("Data not received");
//            }
//        });
//}





//$(document).ready(function () {

//    if ($("#usersTarget").val() != "None") {
//        $("#wrapper").show();
//        DisplayRoles();
//    }
//    else {
//        $("#wrapper").hide();
//    }

//    $("#usersTarget").on("change", function () {
//        if ($("#usersTarget").val() != "None") {
//            $("#wrapper").show();
//            DisplayRoles();
//        }
//        else {
//            $("#wrapper").hide();
//        }
//        //alert("Test is usign JavaScript");
//    });
//});

////function DisplayCheckBoxList() {

////    $listCurrentRoles = $("#rolesTarget");
////    $.ajax(
////        {
////            url: "GetCurrentRoles",
////            type: "GET",
////            dataType: "json",
////            data: { id: $("#usersTarget").val() },
////            success: function (data) {
////                $listCurrentRoles.empty();
////                $.each(data, function () {
////                    alert(this.Name);
////                    $listCurrentRoles.append('<input type="checkbox" name="userRoles" value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
////                });
////            },
////            error: function () {
////                alert("Data not received");
////            }
////        });

////    $listAvailableRoles = $("#availableRolesTarget");
////    $.ajax(
////        {
////            url: "GetAvailableRoles",
////            type: "GET",
////            dataType: "json",
////            data: { id: $("#usersTarget").val() },
////            success: function (data) {
////                $listAvailableRoles.empty();
////                $.each(data, function () {
////                    $listAvailableRoles.append('<input type="checkbox" name="availableRoles" value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
////                });
////            },
////            error: function () {
////                alert("Data not received");
////            }
////        });
////}

////function GetListBoxData(inputUrl, checkBoxName, rolesTarget) {

////    $listRoles = $(rolesTarget);
////    $.ajax(
////        {
////            url: inputUrl,
////            type: "GET",
////            dataType: "json",
////            data: { id: $("#usersTarget").val() },
////            success: function (data) {
////                $listRoles.empty();
////                $.each(data, function () {
////                    var appendString = '<input type="checkbox" name=" ';
////                    appendString.append()
////                    listRoles.append('<input type="checkbox" name=" ' + checkBoxName + ' " value=" ' + this.Name + ' "> ' + this.Name + ' <br>');
////                });
////            },
////            error: function () {
////                alert("Data not received");
////            }
////        });
////}