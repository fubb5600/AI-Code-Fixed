<template>
    <v-dialog v-model="dialogVisible" max-width="500px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-spacer></v-spacer>
                <v-tooltip text="刪除" location="bottom">
                    <template v-slot:activator="{ props }">
                            <v-btn icon="mdi-trash-can" variant="plain" color="error" v-bind="props" @click="deleteEvent"></v-btn>
                    </template>
                </v-tooltip>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-card-text style="padding-top: 0px;">
                <v-container>
                    <div class="d-flex">
                        <v-icon class="me-5 mt-2" icon="mdi-calendar-text" size="small" color="#968E7E"></v-icon>
                        <div class="mb-9">
                            <div class="d-flex align-items-center mb-2">
                                <span class="text-h6 font-weight-bold me-3">{{ eventCalendarForm.EventName }}</span>
                                <v-chip v-if="eventCalendarForm.AllDay" color="success" size="small">All Day</v-chip>
                            </div>
                            <div class="font-weight-medium text-grey-darken-1">{{ eventCalendarForm.Description }}</div>
                        </div>
                    </div>
                    <div class="d-flex align-items-center mb-2">
                        <span class="ml-1 me-4" style="color: #3B7DDD">●</span>
                        <span class="font-weight-bold me-2">開始日期：</span>
                        <span data-kt-calendar="event_start_date">{{ eventCalendarForm.StartDate }}</span>
                    </div>
                    <div class="d-flex align-items-center mb-9">
                        <span class="ml-1 me-4" style="color: #F06445;">●</span>
                        <span class="font-weight-bold me-2">結束日期：</span>
                        <span class="font-weight-medium">{{ eventCalendarForm.EndDate }}</span>
                    </div>
                    <div class="d-flex align-items-center mb-2">
                        <v-icon class="me-5" icon="mdi-map-marker" size="small" color="#968E7E"></v-icon>
                        <div class="font-weight-bold">{{ eventCalendarForm.Location }}</div>
                    </div>
                </v-container>
            </v-card-text>
        </v-card>
    </v-dialog>   
</template>

<script setup lang="ts">
    import { ref, watch, defineProps, defineEmits } from 'vue';
    import { type EventCalendarViewModel } from '@/types/apiInterface';    
    import { type EventApi } from '@fullcalendar/core';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        detail: {
            type: Object as () => EventApi | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Number],
    }>();


    const dialogVisible = ref(false);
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
    

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.detail, (newVal: EventApi | null) => {
        if (newVal) {
            eventCalendarForm.value.Id = parseInt(newVal.id);
            eventCalendarForm.value.EventName = newVal.title;
            eventCalendarForm.value.Description = newVal.extendedProps.content;
            eventCalendarForm.value.Location = newVal.extendedProps.location;
            eventCalendarForm.value.AllDay = newVal.allDay;
            eventCalendarForm.value.Color = newVal.extendedProps.color;

            if (newVal.extendedProps.startStr) {
                eventCalendarForm.value.StartDate = newVal.extendedProps.startStr.split('T')[0];
                eventCalendarForm.value.StartTime = newVal.extendedProps.startTime;
            }

            if (newVal.extendedProps.endStr) {
                eventCalendarForm.value.EndDate = newVal.extendedProps.endStr.split('T')[0];
                eventCalendarForm.value.EndTime = newVal.extendedProps.endTime;
            }

            if (newVal.extendedProps.user) {
                eventCalendarForm.value.UserInfoId = [];
                newVal.extendedProps.user.forEach((user: any) => {
                    eventCalendarForm.value.UserInfoId.push(user.UserInfoId)
                });
            }
        }
    });
   
    const deleteEvent = () => {
        if (eventCalendarForm.value.Id) {
            emit('result', eventCalendarForm.value.Id); //傳給父組件
            closeDialog();
        }
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>



<style scoped>
    .custom-selection-input {
        margin-left: -7px;
    }
</style>