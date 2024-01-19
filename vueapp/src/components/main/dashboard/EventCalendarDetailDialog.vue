<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <v-card-item>
                <v-card-title class="d-flex align-center ma-2">
                    <span class="text-h6 font-weight-bold text-secondary text-ellipsis" align-center>{{ eventCalendarForm.EventName }}</span>
                </v-card-title>
            </v-card-item>
            <v-card-text>
                <div class="mt-8 ml-2">
                    <span class="font-weight-bold">內容：</span>
                    <div class="content-box mt-3 font-weight-medium">{{ eventCalendarForm.Description }}</div>
                </div>
                <div class="d-flex align-items-center mt-8 ml-1">
                    <span class="ml-1 me-4" style="color: #3B7DDD">●</span>
                    <span class="font-weight-bold me-2">開始日期：</span>
                    <span class="font-weight-medium">{{ eventCalendarForm.StartDate }}</span>
                </div>
                <div class="d-flex align-items-center mt-3 ml-1">
                    <span class="ml-1 me-4" style="color: #F06445;">●</span>
                    <span class="font-weight-bold me-2">結束日期：</span>
                    <span class="font-weight-medium">{{ eventCalendarForm.EndDate }}</span>
                </div>
                <div class="d-flex align-items-center mt-6 ml-1 mb-4">
                    <v-icon class="me-5" icon="mdi-map-marker" size="small" color="#968E7E"></v-icon>
                    <div class="font-weight-bold">{{ eventCalendarForm.Location }}</div>
                </div>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="error" variant="flat" @click="deleteEvent">刪除</v-btn>
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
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
    .content-box {
        border-radius: .95rem;
        border: 1px dashed #ccc;
        padding: 20px;
    }
</style>