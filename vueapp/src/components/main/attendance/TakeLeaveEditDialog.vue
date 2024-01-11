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
                        <v-row>
                            <v-row no-gutters>
                                <v-col cols="12">
                                    <div class="font-weight-medium">請假日期(起)</div>
                                </v-col>
                                <v-col cols="6">
                                    <v-text-field v-model="leaveForm.TakeLeaveDateS"
                                                  :readonly="loading"
                                                  :rules="rules.required"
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
                                                  :rules="rules.required"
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
                                                :rules="rules.required2"
                                                clear-icon="mdi-close-circle"
                                                placeholder="...請填寫"
                                                density="compact"
                                                variant="outlined"
                                                clearable>
                                    </v-textarea>
                                </v-col>
                            </v-row>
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
</template>

<script setup lang="ts">
    import { ref, onMounted, watch, defineProps, defineEmits } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type TakeLeaveViewModel, type TakeLeaveDaysRule, type TakeLeave } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';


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
        TEimeE:'',
        Memo: '',
        TakeLeaveTypeId: 0,
    });
    

    watch(() => props.add, (newVal) => {
        initializeFieldForm(newVal);
    });

    watch(() => props.edit, (newVal) => {
        initializeFieldForm(newVal);
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    const initializeFieldForm = (data: any) => {
        if (data) {
            if (data.Id === 0) {
                formTitle.value = "新增請假紀錄";
                leaveForm.value = data;
                leaveForm.value.TSimeS = "09";
                leaveForm.value.TSimeE = "00";
                leaveForm.value.TEimeS = "18";
                leaveForm.value.TEimeE = "00";
            }
            else if (data.Id > 0) {
                formTitle.value = "編輯請假紀錄";
                leaveForm.value.TakeLeaveDateS = formatDateToString(data.TakeLeaveDateS, { pattern: 'YYYY-MM-DD' });
                leaveForm.value.TakeLeaveDateE = formatDateToString(data.TakeLeaveDateE, { pattern: 'YYYY-MM-DD' });
                leaveForm.value.TSimeS = new Date(data.TakeLeaveDateS).getHours().toString().padStart(2, '0');
                leaveForm.value.TSimeE = new Date(data.TakeLeaveDateS).getMinutes().toString().padStart(2, '0');
                leaveForm.value.TEimeS = new Date(data.TakeLeaveDateE).getHours().toString().padStart(2, '0');
                leaveForm.value.TEimeE = new Date(data.TakeLeaveDateE).getMinutes().toString().padStart(2, '0');
                leaveForm.value.Memo = data.Memo;
                leaveForm.value.TakeLeaveTypeId = data.TakeLeaveDaysRuleId ?? '請選擇假別';
                leaveForm.value.Id = data.Id;
            }
        }
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

    onMounted(async () => {
        await getTakeLeaveDaysRule();
    });

    const getTakeLeaveDaysRule = async () => {
        const url = '/api/Main/TakeLeaveDaysRule';

        try {
            const response: ApiResponse<TakeLeaveDaysRule[]> = await get<TakeLeaveDaysRule[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TakeLeaveType.TypeName,
                        value: item.Id,
                    }));
                    leaveItems.value = [{ text: '請選擇假別', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = () => {
        if (props.add?.Id === 0) {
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

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };
</script>
