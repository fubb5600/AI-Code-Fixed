<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-form ref="eventCalendarFormRef">
                    <v-row no-gutters>
                        <v-col cols="12">
                            <div class="font-weight-medium">事件</div>
                            <v-text-field v-model="eventCalendarForm.EventName"
                                          :rules="rules.required"
                                          placeholder="請填寫事件名稱"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <div class="font-weight-medium">描述</div>
                            <v-text-field v-model="eventCalendarForm.Description"
                                          placeholder="請描述事件內容"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <div class="font-weight-medium">地點</div>
                            <v-text-field v-model="eventCalendarForm.Location"
                                          placeholder="請填寫地點"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <EventColorPicker :color="eventCalendarForm.Color" @colorPicked="selectColor" />

                        </v-col>
                        <v-col cols="4">
                            <v-checkbox class="mt-4 custom-selection-input"
                                        v-model="eventCalendarForm.AllDay"
                                        label="All Day"
                                        hide-details></v-checkbox>
                        </v-col>
                    </v-row>
                    <v-row>
                        <v-col cols="6">
                            <div class="font-weight-medium">開始日期</div>
                            <v-text-field v-model="eventCalendarForm.StartDate"
                                          :rules="rules.required"
                                          density="compact"
                                          variant="outlined"
                                          type="date"
                                          hide-details
                                          @change="blockDate"
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="6" v-show="!eventCalendarForm.AllDay">
                            <div class="font-weight-medium">開始時間</div>
                            <v-text-field v-model="eventCalendarForm.StartTime"
                                          density="compact"
                                          variant="outlined"
                                          type="time"
                                          hide-details
                                          @change="blockDate"
                                          clearable></v-text-field>
                        </v-col>
                    </v-row>
                    <v-row>
                        <v-col cols="6">
                            <div class="font-weight-medium">結束日期</div>
                            <v-text-field v-model="eventCalendarForm.EndDate"
                                          :rules="rules.required"
                                          density="compact"
                                          variant="outlined"
                                          type="date"
                                          :readonly="isRead"
                                          :clearable="!isRead"
                                          persistent-hint
                                          hint="若填寫開始時間，結束日期將會鎖死"></v-text-field>
                        </v-col>
                        <v-col cols="6" v-show="!eventCalendarForm.AllDay">
                            <div class="font-weight-medium">結束時間</div>
                            <v-text-field v-model="eventCalendarForm.EndTime"
                                          density="compact"
                                          variant="outlined"
                                          type="time"
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <v-select v-model="eventCalendarForm.UserInfoId"
                                      :rules="rules.required"
                                      label="人員選取"
                                      item-title="text"
                                      item-value="value"
                                      :items="userItems"
                                      chips
                                      multiple
                                      density="compact"
                                      variant="outlined"
                                      clearable></v-select>
                        </v-col>
                    </v-row>
                </v-form>
            </v-card-text>
            <v-card-actions class="bg-warning px-6 py-5">
                <div style="display: flex; justify-content: flex-start;">
                    <v-btn color="error" variant="flat" v-if="eventCalendarForm.Id > 0" @click="deleteEvent">刪除</v-btn>
                </div>
                <div style="display: flex; justify-content: flex-end; align-items: flex-end; flex-grow: 1;">
                    <v-btn color="secondary" variant="flat" :loading="loading" @click="save">儲存</v-btn>
                    <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
                </div>
            </v-card-actions>
        </v-card>
    </v-dialog>

    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>

<script setup lang="ts">
    import { ref, watch, defineProps, defineEmits, onMounted } from 'vue';
    import { get, post, put, del, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type EventCalendarViewModel, type UserInfo, type EventCalendarWithPeopleViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { type DeleteDialogConfig } from '@/types/vueInterface';
    import { type DateSelectArg, type EventApi } from '@fullcalendar/core';
    import EventColorPicker from '@/components/main/system/EventColorPicker.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue'


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => DateSelectArg | null,
            default: null,
        },
        edit: {
            type: Object as () => EventApi | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const isRead = ref(false);
    const userItems = ref<SelectedOption[]>([]);
    const sUser = ref<number[]>([]);
    const formTitle = ref('');
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const newUserInfo = ref<EventCalendarWithPeopleViewModel[]>([]);
    const eventCalendarFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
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
    const defaultData = ref<EventCalendarViewModel>({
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
    const actionMode = ref('');

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增事件";
            eventCalendarForm.value = Object.assign({}, defaultData.value);
            eventCalendarForm.value.StartDate = newVal.startStr;

            const endDateTime = new Date(newVal.endStr);
            endDateTime.setDate(endDateTime.getDate() - 1);
            eventCalendarForm.value.EndDate = endDateTime.toISOString().split('T')[0];
            eventCalendarForm.value.AllDay = true;
            blockDate();
        }
    });

    watch(() => props.edit, (newVal: EventApi | null) => {
        if (newVal) {
            formTitle.value = "編輯事件";
            eventCalendarForm.value = Object.assign({}, defaultData.value);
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

            blockDate();
        }
    });



    onMounted(async () => {
        await getUser();
    });

    const getUser = async () => {
        const url = '/api/Main/UserInfo/GetByUser';
        const param = { Id: userItems.value };

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.EnglishName,
                        value: item.Id,
                    }));
                    userItems.value = options;
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = () => {
        if (eventCalendarForm.value.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await eventCalendarFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/EventCalendar';
        const data = eventCalendarForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }

        loading.value = false;
    };

    const updateData = async () => {
        const { valid } = await eventCalendarFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/EventCalendar';
        const data = eventCalendarForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
        loading.value = false;
    };

    const deleteData = async (Id: number) => {
        const url = '/api/Main/EventCalendar';
        const data: DeleteViewModel = {
            Id: [Id]
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const deleteEvent = () => {
        if (eventCalendarForm.value.Id) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [eventCalendarForm.value.Id];
            deleteDialog.value.visible = true;
        }
    };

    const deleteDialogResult = async (id: number) => {
        if (id) {
            deleteData(id);
        }
    };

    const selectColor = (color: string) => {
        eventCalendarForm.value.Color = color;
    };

    const blockDate = () => {
        // 當非All Day時，開始時間若有填寫，直接鎖死結束日期填寫
        if (!eventCalendarForm.value.AllDay && eventCalendarForm.value.StartTime) {
            eventCalendarForm.value.EndDate = eventCalendarForm.value.StartDate;
            isRead.value = true;
        }
        else {
            isRead.value = false;
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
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