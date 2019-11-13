$(document).ready(function () /*function is being run*/ {

    $('#staffGroup').hide();

    $('#userRole').change(function () {

        if ($(this).val() == 'Staff') {
            $('#staffGroup').show;
        }
        else {
            $('#staffGroup').hide();
        }

    });

});