function generateButtonHtml(buttons) {

    var engSelEl = document.getElementById("engSelect");

    $(engSelEl).empty();

    var funcs = [];

    for (var _i = 0; _i < buttons; _i++) {
        (function (i) {
            funcs[i] = function () {
                if (i == 0) {
                    i = '';
                    var ButText = 'Plot All';
                }
                else {
                    var ButText = "Plot Eng "
                };
                // html = html + "<button class='accordionButton' type='button' onclick='accordionMenu(" {accordionMenuNum}" )'>Chart {section} Config</button>"

                $(engSelEl).append("<button class='formSubmitButton' type='button' onclick='plotHeatMap(" + i + " )'>" + ButText + i + "</button>");
            }
        })(_i);
    };
    for (var j = 0; j < buttons; j++) {
        if (buttons > 0) {
            funcs[j]();
        }
    };
}