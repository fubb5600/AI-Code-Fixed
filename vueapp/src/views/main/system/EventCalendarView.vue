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


    <EventCalendarEditDialog v-model="eventCalendarEditDialog.visible" @result="eventCalendarDialogResult" @param="eventCalendarDialogParam" :add="eventCalendarEditDialog.add" :edit="eventCalendarEditDialog.edit" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>



<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type EventCalendarViewModel, type EventViewModel, type EventCalendarQueryViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { type EventCalendarEditDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { CalendarForEventType } from '@/utils/conversionUtils';
    import EventCalendarEditDialog from '@/components/main/system/EventCalendarEditDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';

    // FullCalendar
    import FullCalendar from '@fullcalendar/vue3';
    import dayGridPlugin from '@fullcalendar/daygrid';
    import timeGridPlugin from '@fullcalendar/timegrid';
    import interactionPlugin from '@fullcalendar/interaction';
    import listPlugin from '@fullcalendar/list';
    import { type CalendarOptions, type EventApi, type DateSelectArg, type EventClickArg, type EventInput } from '@fullcalendar/core';
    import zhLocale from '@fullcalendar/core/locales/zh-tw';

    const actionMode = ref('');
    const fullCalendarRef = ref<InstanceType<typeof FullCalendar>>();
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
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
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

    const preMonthClick = () => {
        if (fullCalendarRef.value) {
            const calendarApi = fullCalendarRef.value.getApi();
            calendarApi.prev();

            const startTime = calendarApi.view.activeStart;
            const endTime = calendarApi.view.activeEnd;
            console.log('pre:' + startTime, endTime);

            search(startTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }), endTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }));
        }
    };

    const nextMonthClick = () => {
        if (fullCalendarRef.value) {
            const calendarApi = fullCalendarRef.value.getApi();
            calendarApi.next();

            const startTime = calendarApi.view.activeStart;
            const endTime = calendarApi.view.activeEnd;

            search(startTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }), endTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }));
        }
    };

    const todayClick = () => {
        if (fullCalendarRef.value) {
            const calendarApi = fullCalendarRef.value.getApi();
            calendarApi.today();

            searchItem();
        }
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
            locale: zhLocale,
            selectable: true,
            weekends: true,
            selectMirror: true,
            dayMaxEvents: true,
            select: dateSelect,
            eventClick: eventClick,
            customButtons: {
                prev: {
                    click: preMonthClick as any
                },
                next: {
                    click: nextMonthClick as any
                },
                today: {
                    text: '今天',
                    click: todayClick as any
                }
            },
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

    const search = async (startTime: string, endTime: string) => {
        const url = '/api/Main/EventCalendar';
        const param: EventCalendarQueryViewModel =
        {
            StartTime: startTime,
            EndTime: endTime
        };

        try {
            const response: ApiResponse<any> = await get<any>(url, param);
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

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/EventCalendar';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`刪除成功！`);

                if (fullCalendarRef.value) {
                    const calendarApi = fullCalendarRef.value.getApi();

                    const startTime = calendarApi.view.activeStart;
                    const endTime = calendarApi.view.activeEnd;

                    search(startTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }), endTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }));
                }
            }
            else {
                openErrorDialog(`刪除失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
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

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const eventCalendarDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);

            if (fullCalendarRef.value) {
                const calendarApi = fullCalendarRef.value.getApi();

                const startTime = calendarApi.view.activeStart;
                const endTime = calendarApi.view.activeEnd;

                search(startTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }), endTime.toLocaleString('en-US', { timeZone: 'Asia/Taipei' }));
            }

        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const eventCalendarDialogParam = async (Id: number) => {
        if (Id) {
            deleteDialog.value.Id = [Id];
            deleteDialog.value.visible = true;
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