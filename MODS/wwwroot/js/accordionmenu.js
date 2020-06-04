//js function to make accordion style menus smoothly extend and retract wehn user clicks them

function accordionMenu(n) {
	var accordion_buttons = document.getElementsByClassName("accordionButton");
	var accordion_panels = document.getElementsByClassName("accordionPanelDiv");
	if (accordion_buttons.length > 0) {
	    try {
	        accordion_buttons[n].classList.toggle("aB_active");	//for button colour
	        accordion_panels[n].classList.toggle("aP_active");		//for panel outline
	    } catch (e) {

	    }
        
        if (accordion_panels[n].style.maxHeight) {	//if max height != 0
            accordion_panels[n].style.maxHeight = null;
        } else {
            accordion_panels[n].style.maxHeight = accordion_panels[n].scrollHeight + 20 + "px";
        };
    };
}

function accordionMenuResize(n) {
    var accordion_panels = document.getElementsByClassName("accordionPanelDiv");
    accordion_panels[n].style.maxHeight = accordion_panels[n].scrollHeight + 20 + "px";
}