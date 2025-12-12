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
                <v-form ref="leaveFormRef">
                    <v-container>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="font-weight-medium">請假日期(起)</div>
                            </v-col>
                            <v-col cols="6">
                                <v-text-field v-model="leaveForm.TakeLeaveDateS"
                                              :rules="[rules.required,dateValidator]"
                                              density="compact"
                                              placeholder="請填寫請假日期(起)"
                                              type="date"
                                              variant="outlined"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <v-select v-model="leaveForm.TSimeS"
                                          :rules="rules.required"
                                          :readonly="loading"
                                          :items="tsItemS"
                                          density="compact"
                                          variant="outlined"></v-select>
                            </v-col>
                            <v-col cols="2">
                                <v-select v-model="leaveForm.TSimeE"
                                          :rules="rules.required"
                                          :readonly="loading"
                                          :items="tsItemE"
                                          density="compact"
                                          variant="outlined"></v-select>
                            </v-col>
                        </v-row>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="font-weight-medium">請假日期(迄)</div>
                            </v-col>
                            <v-col cols="6">
                                <v-text-field v-model="leaveForm.TakeLeaveDateE"
                                              :rules="[rules.required,dateValidator]"
                                              placeholder="請填寫請假日期(迄)"
                                              density="compact"
                                              variant="outlined"
                                              type="date"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <v-select v-model="leaveForm.TEimeS"
                                          :rules="rules.required"
                                          :items="teItemS"
                                          density="compact"
                                          variant="outlined"></v-select>
                            </v-col>
                            <v-col cols="2">
                                <v-select v-model="leaveForm.TEimeE"
                                          :rules="rules.required"
                                          :items="teItemE"
                                          density="compact"
                                          variant="outlined"></v-select>
                            </v-col>
                        </v-row>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="font-weight-medium">假別</div>
                                <v-select v-model="leaveForm.TakeLeaveTypeId"
                                          :rules="rules.required"
                                          :items="leaveItems"
                                          item-title="text"
                                          item-value="value"
                                          density="compact"
                                          variant="outlined"></v-select>
                            </v-col>
                            <v-col cols="12">
                                <div class="font-weight-medium">請假說明</div>
                                <v-textarea v-model="leaveForm.Memo"                                            
                                            clear-icon="mdi-close-circle"
                                            placeholder="...請填寫"
                                            density="compact"
                                            variant="outlined"
                                            clearable>
                                </v-textarea>
                            </v-col>
                        </v-row>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="font-weight-bold">病假上傳</div>
                                <v-file-input class="mt-4"
                                              v-model="sickFile"
                                              label="請選擇檔案"
                                              prepend-icon="mdi-paperclip"
                                              density="compact"
                                              variant="outlined">
                                </v-file-input>
                            </v-col>
                            <v-col cols="12" v-if="leaveForm.FileName !== ''">
                                <div class="font-weight-bold">附件 :</div>
                                <v-list>
                                    <v-list-item-title class="ml-5">
                                        <a href="#" @click="downloadFile(leaveForm.Path, leaveForm.FileName)">
                                            {{ leaveForm.FileName }}
                                        </a>
                                    </v-list-item-title>
                                </v-list>
                            </v-col>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" :loading="loading" @click="save">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>

    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />

</template>

<script setup lang="ts">
    import { ref, onMounted, watch } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type TakeLeaveViewModel, type TakeLeaveType, type TakeLeave, type FileViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { useStore } from 'vuex';
    import MessageDialog from '@/components/MessageDialog.vue';
    import { type MessageDialogConfig } from '@/types/vueInterface';


    const store = useStore();

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => TakeLeaveViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => TakeLeave | null,
            default: null,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const formTitle = ref('');
    const leaveFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const sickFile = ref<File[]>([]);
    const leaveItems = ref<SelectedOption[]>([]);
    const tsItemS = ref(['09', '10', '11', '12', '13', '14', '15', '16', '17', '18']);
    const tsItemE = ref(['00', '30']);
    const teItemS = ref(['09', '10', '11', '12', '13', '14', '15', '16', '17', '18']);
    const teItemE = ref(['00', '30']);
    const leaveForm = ref<TakeLeaveViewModel>({
        Id: 0,
        TakeLeaveDateS: '',
        TSimeS: '',
        TSimeE:'',
        TakeLeaveDateE: '',
        TEimeS: '',
        TEimeE: '',
        LunchS: '',
        LunchE: '',
        WorkS: '',
        WorkE: '',
        Memo: '',
        TakeLeaveTypeId: 0,
        FileName: '',
        UploadDate: '',
        Path: '',
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });


    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增請假紀錄";
            leaveForm.value = newVal;
            //leaveForm.value.TSimeS = "09";
            //leaveForm.value.TSimeE = "00";
            //leaveForm.value.TEimeS = "18";
            //leaveForm.value.TEimeE = "00";

            const [hours, minuts] = store.state.UserData.Company.WorkHourStart.split(':');
            const [houre, minute] = store.state.UserData.Company.WorkHourEnd.split(':');
            leaveForm.value.TSimeS = hours;
            leaveForm.value.TSimeE = minuts;
            leaveForm.value.TEimeS = houre;
            leaveForm.value.TEimeE = minute;
            leaveForm.value.WorkS = store.state.UserData.Company.WorkHourStart;
            leaveForm.value.WorkE = store.state.UserData.Company.WorkHourEnd;
            leaveForm.value.LunchS = store.state.UserData.Company.LunchBreakStart;
            leaveForm.value.LunchE = store.state.UserData.Company.LunchBreakEnd;
        }
    });

    watch(() => props.edit, (newVal) => {      
        if (newVal) {
            formTitle.value = "編輯請假紀錄";
            leaveForm.value = {
                ...newVal,
                TakeLeaveDateS: formatDateToString(newVal.TakeLeaveDateS, { pattern: 'YYYY-MM-DD' }),
                TakeLeaveDateE: formatDateToString(newVal.TakeLeaveDateE, { pattern: 'YYYY-MM-DD' }),
                TSimeS: new Date(newVal.TakeLeaveDateS).getHours().toString().padStart(2, '0'),
                TSimeE: new Date(newVal.TakeLeaveDateS).getMinutes().toString().padStart(2, '0'),
                TEimeS: new Date(newVal.TakeLeaveDateE).getHours().toString().padStart(2, '0'),
                TEimeE: new Date(newVal.TakeLeaveDateE).getMinutes().toString().padStart(2, '0'),
                WorkS: store.state.UserData.Company.WorkHourStart,
                WorkE: store.state.UserData.Company.WorkHourEnd,
                LunchS: store.state.UserData.Company.LunchBreakStart,
                LunchE: store.state.UserData.Company.LunchBreakEnd,
            };
        }
    });

    onMounted(async () => {
        await getTakeLeaveType();
    });

    //日期起不可大於日期迄
    const dateValidator = (value: string) => {
        if (leaveForm.value.TakeLeaveDateS.trim() !== "" && leaveForm.value.TakeLeaveDateE.trim() !== "") {
            if (leaveForm.value.TakeLeaveDateS > leaveForm.value.TakeLeaveDateE) {
                return '請重新選擇日期';
            }
        }
        return true;
    };


    const getTakeLeaveType = async () => {
        const url = '/api/Main/TakeLeaveType';

        try {
            const response: ApiResponse<TakeLeaveType[]> = await get<TakeLeaveType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    leaveItems.value = [{ text: '不限', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    //確認是否還有特休假可以使用
    const checkIsAddTakeLeave = async () => {
        const url = '/api/Main/AnnualLeave';
        const param: AnnualLeaveViewModel = {
            UserInfoId: store.state.UserData.Id,
            TakeLeaveId: leaveForm.value.Id
        };

        let IsAdd = false;
        let Hours = 0;
        try {
            const response: ApiResponse<AnnualLeaveViewModel[]> = await get<AnnualLeaveViewModel[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                //特休剩餘時數
                Hours = data.filter(i => i.SettlementDateS <= leaveForm.value.TakeLeaveDateS && i.SettlementDateE >= leaveForm.value.TakeLeaveDateE)!.reduce((sum, item) => sum + item.UnUseHours, 0);
                if (Hours > 0) {
                    //請假時數
                    const takeLeaveHours = await calculateTakeLeaveTime();
                    if (Hours >= takeLeaveHours) {
                        IsAdd = true;
                    }
                    else {
                        IsAdd = false;
                    }
                }
                else {
                    IsAdd = false;
                }
            } else {
                IsAdd = false;
            }
        } catch (error: any) {
            IsAdd = false;
        }

        return { IsAdd, Hours }
    };

    //計算當前請特休假時數
    const calculateTakeLeaveTime = async () => {
        let hours = 0;
        const url = '/api/Main/TakeLeave/GetTakeLeaveTotalHours';
        const data = leaveForm.value;

        try {
            const response: ApiResponse<any> = await get<any>(url, data);
            if (response.StatusCode === 200) {
                hours = response.Data;
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
        return hours;
    };

    const save = async () => {
        const { valid } = await leaveFormRef.value?.validate();
        if (!valid) return;

        //先確認日期起迄非空白
        if (leaveForm.value.TakeLeaveDateS === '' || leaveForm.value.TakeLeaveDateE === '') {
            return;
        }      

        //如果假別是特休，先確認有剩餘時數才允許送出
        if (leaveForm.value.TakeLeaveTypeId === 1) {
            const result = await checkIsAddTakeLeave();
            if (!result.IsAdd) {
                if (props.add !== null) {
                    openErrorDialog(`可使用特休時數為 ${result.Hours} 小時`);
                }
                else {
                    openErrorDialog(`可使用特休時數為 ${result.Hours} 小時\n(包含原請假時數)`);
                }
                return;
            }       
        }
        
        if (props.add !== null) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await leaveFormRef.value?.validate();
        if (!valid) return;
        
        loading.value = true;

        const url = '/api/Main/TakeLeave';
        const data = leaveForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                leaveForm.value.Id = response.Data;
                if (sickFile.value.length > 0) {
                    await saveFile(leaveForm.value.Id);
                }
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
        const { valid } = await leaveFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/TakeLeave';
        const data = leaveForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                if (sickFile.value.length > 0) {
                    await saveFile(leaveForm.value.Id);
                }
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

    const saveFile = async (Id: number) => {
        const url = '/api/Main/TakeLeave/UploadFile';
        const formData: FileViewModel = {
            Id: Id,
            FormFilesDTO: {
                Files: sickFile.value
            }
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, formData, 'formData');
            //if (response.StatusCode === 201) {
            //    confirmResult(true);
            //} else {
            //    confirmResult(false);
            //}
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const downloadFile = async (Path: string, FileName: string) => {
        const url = '/api/Main/TakeLeave/GetFile';
        const param = { FilePath: Path };

        try {
            const response: ApiResponse<any> = await get<any>(url, param, 'blob');
            if (response instanceof Blob) {
                const _url = window.URL.createObjectURL(response);

                const link = document.createElement('a');
                link.href = _url;
                link.setAttribute('download', FileName);
                document.body.appendChild(link);
                link.click();
            } else {
                console.error('查無檔案');
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });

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
