window.randevuTakvimi = {
    initTakvim: function (elementId, events, dotNetHelper) {
        var calendarEl = document.getElementById(elementId);

        var calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'dayGridMonth',
            height: 'auto',
            eventDisplay: 'block',
            locale: 'tr',     
            firstDay: 1,  

            events: events.map(e => ({
                id: e.id,
                title: e.title,
                start: e.start,
                end: e.end
            })),

            eventClick: function (info) {
                var id = info.event.id;
                dotNetHelper.invokeMethodAsync('TalepSecildi', id);
            }
        });

        calendar.render();
    }
};
