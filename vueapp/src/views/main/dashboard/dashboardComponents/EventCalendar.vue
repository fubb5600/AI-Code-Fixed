<template>
    <v-card class="calendar-card">
        <v-card-title>
            <div class="d-sm-flex align-center">
                <h6 class="title text-h6 font-weight-black text-primary">行事曆</h6>
                <v-spacer></v-spacer>
                <div class="ml-auto">
                    <v-tooltip text="前往行事曆設定" location="bottom">
                        <template v-slot:activator="{ props }">
                            <v-avatar color="#2469ce">
                                <v-btn icon="mdi-rocket" variant="plain" color="#fff" v-bind="props" @click="navigateToRoute"></v-btn>
                            </v-avatar>                    
                        </template>
                    </v-tooltip>
                </div>
            </div>
            <v-icon class="me-3 text-grey-darken-1" icon="mdi-tag-multiple" size="x-small"></v-icon>
            <span class="text-body-1 text-grey-darken-1">首頁僅提供檢視及刪除功能</span>
        </v-card-title>
        <hr style="border:1px dashed #ccc;">
        <v-card-item class="mt-5">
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
        </v-card-item>
    </v-card>


    <EventCalendarDetailDialog v-model="eventCalendarDetailDialog.visible" @result="eventCalendarDetailResult" :detail="eventCalendarDetailDialog.detail" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>



<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { useRouter } from 'vue-router';
    import { type EventCalendarDetailDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type EventViewModel, type EventCalendarQueryViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { CalendarForEventType } from '@/utils/conversionUtils';    
    import EventCalendarDetailDialog from '@/components/main/dashboard/EventCalendarDetailDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';

    // FullCalendar
    import FullCalendar from '@fullcalendar/vue3';
    import dayGridPlugin from '@fullcalendar/daygrid';
    import timeGridPlugin from '@fullcalendar/timegrid';
    import interactionPlugin from '@fullcalendar/interaction';
    import listPlugin from '@fullcalendar/list';
    import { type CalendarOptions, type EventInput, type EventApi, type EventClickArg } from '@fullcalendar/core';
    import zhLocale from '@fullcalendar/core/locales/zh-tw';

    const router = useRouter();

    const fullCalendarRef = ref<InstanceType<typeof FullCalendar>>();
    const currentEvents = ref<EventInput[]>([]);
    const eventCalendarDetailDialog = ref<EventCalendarDetailDialogConfig>({
        visible: false,
        detail: null,
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });


    const eventClick = (clickInfo: EventClickArg) => {
        if (clickInfo.event.title) {
            detailEvent(clickInfo.event);
        }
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
            locale: zhLocale,
            selectable: true,
            weekends: true,
            selectMirror: true,
            dayMaxEvents: true,
            eventClick: eventClick,
            customButtons: {
                prev: {
                    click: preMonthClick as any
                },
                next: {
                    click: nextMonthClick as any
                },
                today: {
                    text: 'today',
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

    const detailEvent = (event: EventApi) => {
        eventCalendarDetailDialog.value.detail = event;
        eventCalendarDetailDialog.value.visible = true;
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const eventCalendarDetailResult = async (Id: number) => {
        if (Id) {
            deleteDialog.value.Id = [Id];
            deleteDialog.value.visible = true;
        }
    };

    const  navigateToRoute = () =>{
      router.push({ name: 'EventCalendarView' });
    }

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