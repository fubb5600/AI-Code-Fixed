<template>
    <v-dialog v-model="dialogVisible" max-width="500px" persistent>
        <v-card>
            <template v-slot:title>
                <v-icon icon="mdi-checkbox-marked-outline"
                        size="24"
                        color="secondary"
                        class="me-1 pb-1"></v-icon>
                <span class="text-h6 font-weight-bold" style="color: #199dba;">{{ formTitle }}</span>
            </template>

            <v-divider class="mt-3"></v-divider>

            <v-card-text>
                <v-form ref="eventCalendarFormRef">
                    <v-row>

                        <v-col cols="12">
                            <div class="text-subtitle-1 text-medium-emphasis mt-n3">事件</div>
                            <v-text-field v-model="eventCalendarForm.EventName"
                                          :rules="rules.required"
                                          placeholder="請填寫事件名稱"
                                          density="compact"
                                          variant="outlined"
                                          hide-details
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <div class="text-subtitle-1 text-medium-emphasis mt-n3">描述</div>
                            <v-text-field v-model="eventCalendarForm.Description"
                                          placeholder="請描述事件內容"
                                          density="compact"
                                          variant="outlined"
                                          hide-details
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <div class="text-subtitle-1 text-medium-emphasis mt-n3">地點</div>
                            <v-text-field v-model="eventCalendarForm.Location"
                                          placeholder="請填寫地點"
                                          density="compact"
                                          variant="outlined"
                                          hide-details
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="12">
                            <EventColorPicker :color="eventCalendarForm.Color"  @colorPicked="selectColor"/>

                        </v-col>
                        <v-col cols="4">
                            <v-checkbox class="mt-n3"
                                        v-model="eventCalendarForm.AllDay"
                                        label="All Day"
                                        hide-details></v-checkbox>
                        </v-col>
                    </v-row>
                    <v-row>
                        <v-col cols="6">
                            <div class="text-subtitle-1 text-medium-emphasis mt-n3">開始日期</div>
                            <v-text-field v-model="eventCalendarForm.StartDate"
                                          :rules="rules.required"
                                          density="compact"
                                          variant="outlined"
                                          type="date"
                                          hide-details
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="6" v-show="!eventCalendarForm.AllDay">
                            <div class="text-subtitle-1 text-medium-emphasis mt-n3">開始時間</div>
                            <v-text-field v-model="eventCalendarForm.StartTime"
                                          density="compact"
                                          variant="outlined"
                                          type="time"
                                          clearable></v-text-field>
                        </v-col>
                    </v-row>
                    <v-row>
                        <v-col cols="6">
                            <div class="text-subtitle-1 text-medium-emphasis mt-n3">結束日期</div>
                            <v-text-field v-model="eventCalendarForm.EndDate"
                                          :rules="rules.required"
                                          density="compact"
                                          variant="outlined"
                                          type="date"
                                          hide-details
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="6" v-show="!eventCalendarForm.AllDay">
                            <div class="text-subtitle-1 text-medium-emphasis mt-n3">結束時間</div>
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
            <v-card-actions class=" bg-warning px-6 py-5" style="display: flex; justify-content: space-between;">
                <v-btn color="red" variant="flat" @click="deleteEvent">刪除</v-btn>
                <div>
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
    import { type EventCalendarViewModel, type UserInfo, type EventCalendarWithPeopleViewModel} from '@/types/apiInterface';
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
        Id: 0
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
        const param = { Id: Id };

        try {
            const response: ApiResponse<any> = await del<any>(url, param);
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
            deleteDialog.value.Id = eventCalendarForm.value.Id;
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

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
