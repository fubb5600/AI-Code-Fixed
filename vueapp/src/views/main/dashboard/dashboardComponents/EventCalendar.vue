<template>
    <v-card class="calendar-card">
        <FullCalendar ref="fullCalendarRef"
                      :options='calendarOptions'>
            <template v-slot:eventContent='arg'>
                <div class="event-content">
                    <div v-if="!arg.event.allDay" class="fc-daygrid-event-dot"></div>
                    <div v-if="!arg.event.allDay" class="fc-event-time">{{ arg.timeText }}</div>
                    <div class="fc-event-title">{{ arg.event.title }}</div>
                </div>
            </template>
        </FullCalendar>
    </v-card>
</template>



<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type EventCalendarViewModel, type EventViewModel } from '@/types/apiInterface';
    import { CalendarForEventType } from '@/utils/conversionUtils';

    // FullCalendar
    import FullCalendar from '@fullcalendar/vue3';
    import dayGridPlugin from '@fullcalendar/daygrid';
    import timeGridPlugin from '@fullcalendar/timegrid';
    import interactionPlugin from '@fullcalendar/interaction';
    import listPlugin from '@fullcalendar/list';
    import { type CalendarOptions, type EventInput } from '@fullcalendar/core';


    const currentEvents = ref<EventInput[]>([]);
    const calendarOptions = ref<CalendarOptions>(
        {
            plugins: [
                dayGridPlugin,
                timeGridPlugin,
                interactionPlugin,
                listPlugin,
            ],
            initialView: 'dayGridMonth',
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,dayGridWeek,listDay',
            },
            selectable: true,
            weekends: true,
            selectMirror: true,
            dayMaxEvents: true,
        });



    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/EventCalendar';

        try {
            const response: ApiResponse<any> = await get<any>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;

                if (data) {
                    const getEvents: EventInput[] = data.map((event: EventViewModel) => ({
                        ...event,
                        backgroundColor: CalendarForEventType(event.backgroundColor),
                        borderColor: CalendarForEventType(event.backgroundColor),
                    }));

                    currentEvents.value = getEvents;
                    calendarOptions.value.events = currentEvents.value;
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error);
        }
    };

</script>

<style>
    .event-content {
        display: flex;
        align-items: center;
    }
</style>