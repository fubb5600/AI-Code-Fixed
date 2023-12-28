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

    
    <EventCalendarEditDialog v-model="eventCalendarEditDialog.visible" @result="eventCalendarDialogResult" :add="eventCalendarEditDialog.add" :edit="eventCalendarEditDialog.edit" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
</template>



<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type EventCalendarViewModel, type EventViewModel } from '@/types/apiInterface';
    import { type EventCalendarEditDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { CalendarForEventType } from '@/utils/conversionUtils';
    import MessageDialog from '@/components/MessageDialog.vue';
    import EventCalendarEditDialog from '@/components/main/system/EventCalendarEditDialog.vue'
   
    // FullCalendar
    import FullCalendar from '@fullcalendar/vue3';
    import dayGridPlugin from '@fullcalendar/daygrid';
    import timeGridPlugin from '@fullcalendar/timegrid';
    import interactionPlugin from '@fullcalendar/interaction';
    import listPlugin from '@fullcalendar/list';
    import { type CalendarOptions, type EventApi, type DateSelectArg, type EventClickArg, type EventInput } from '@fullcalendar/core';


    const actionMode = ref('');
    const currentEvents = ref<EventInput[]>([]);
    const eventCalendarEditDialog = ref<EventCalendarEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });   
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    const eventCalendarForm = ref<EventCalendarViewModel>({
        Id: 0,
        EventName: '',
        Description: '',
        Location: '',
        AllDay: false,
        StartDate: '',
        StartTime: '',
        EndDate: '',
        EndTime: '',
        Color: '',
        UserInfoId: []
    });

    const dateSelect = (selectInfo: DateSelectArg) => {
        const calendarApi = selectInfo.view.calendar;
        calendarApi.unselect(); // clear date selection

        addEvent(selectInfo);
    };

    const eventClick = (clickInfo: EventClickArg) => {
        if (clickInfo.event.title) {
            editEvent(clickInfo.event);
        }
    };

    const handleWeekendsToggle = () => {
        calendarOptions.value.weekends = !calendarOptions.value.weekends // update a property
    };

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
            //editable: true, //不可拖曳
            selectable: true,
            weekends: true,
            selectMirror: true,
            dayMaxEvents: true,
            select: dateSelect,
            eventClick: eventClick,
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

    const addEvent = (selectInfo: DateSelectArg) => {
        actionMode.value = '新增';
        eventCalendarEditDialog.value.add = selectInfo;
        eventCalendarEditDialog.value.visible = true;
    };

    const editEvent = (event: EventApi) => {
        actionMode.value = '更新';
        eventCalendarEditDialog.value.edit = event;
        eventCalendarEditDialog.value.visible = true;
    };     

    const eventCalendarDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem();
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const openSuccessDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '成功';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-check-circle-outline',
            color: 'success',
        };
    }

    const openErrorDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '失敗';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-alert-circle-outline',
            color: 'error',
        };
    }
</script>

<style>
    .event-content {
        display: flex;
        align-items: center;
    }
</style>