function generateButtonHtml(buttonLabels, engineCount) {

    var engSelEl = document.getElementById("engSelect");

    $(engSelEl).empty();

    var funcs = [];

   // var engineCount = buttonLabels.count;

    for (var _i = 0; _i < engineCount; _i++) {
        (function (i) {
            funcs[i] = function () {
                if (i == 0) {
                    i = '';
                    var BtnText = 'Plot All';
                }
                else {
                    var BtnText = "Plot Eng " + buttonLabels[i];
                };
                // html = html + "<button class='accordionButton' type='button' onclick='accordionMenu(" {accordionMenuNum}" )'>Chart {section} Config</button>"

                $(engSelEl).append("<button class='formSubmitButton' type='button' onclick='plotHeatMap(" + i + " )'>" + BtnText + "</button>");
            }
        })(_i);
    };
    for (var j = 0; j < engineCount; j++) {
        if (engineCount > 0) {
            funcs[j]();
        }
    };
}