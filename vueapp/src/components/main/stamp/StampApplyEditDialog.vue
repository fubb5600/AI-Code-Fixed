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
                <v-form ref="stampApplyFormRef">
                    <v-container>
                        <v-row justify="center">
                            <v-row no-gutters>
                                <v-col cols="12">
                                    <div class="font-weight-medium">發文字號</div>
                                </v-col>
                                <v-col cols="12">
                                    <v-text-field v-model="stampApplyForm.IssueNumber"
                                                  :rules="rules.required"
                                                  density="compact"
                                                  variant="outlined"
                                                  clearable></v-text-field>
                                </v-col>
                                <v-col cols="12">
                                    <div class="font-weight-medium">用印類別</div>
                                    <v-select v-model="stampApplyForm.StampTypeId"
                                              :rules="rules.required"
                                              :items="stampItems"
                                              item-title="text"
                                              item-value="value"
                                              density="compact"
                                              variant="outlined">
                                    </v-select>
                                </v-col>
                            </v-row>
                            <v-row no-gutters>
                                <v-col cols="12">
                                    <div class="font-weight-medium">用印單位</div>
                                    <v-autocomplete v-model="stampApplyForm.CooperationUnitId"
                                                    :rules="rules.required"
                                                    :items="unitItems"
                                                    item-title="text"
                                                    item-value="value"
                                                    density="compact"
                                                    variant="outlined"></v-autocomplete>
                                </v-col>
                                <v-col cols="12">
                                    <div class="font-weight-medium">用印說明</div>
                                    <v-textarea v-model="stampApplyForm.Description"
                                                :rules="rules.required"
                                                placeholder="...請填寫"
                                                clear-icon="mdi-close-circle"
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
    import { type StampApplyViewModel, type StampApply, type StampType, type CooperationUnit } from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => StampApplyViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => StampApply | null,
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
    };

    const formTitle = ref('');
    const stampApplyFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const unitItems = ref<SelectedOption[]>([]);
    const stampItems = ref<SelectedOption[]>([]);
    const stampApplyForm = ref<StampApplyViewModel>({
        Id: 0,
        Description: '',
        IssueNumber: '',
        UserInfoId: 0,
        StampTypeId: 0,
        CooperationUnitId: 0
    });


    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增用印紀錄";
            stampApplyForm.value = newVal;
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯用印紀錄";
            stampApplyForm.value = newVal;
        }
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

   

    onMounted(() => {
        getStampType();
        getCooperationUnit();
    });

    const getStampType = async () => {
        const url = '/api/Main/StampApply/GetStampType';

        try {
            const response: ApiResponse<StampType[]> = await get<StampType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    stampItems.value = [{ text: '請選擇用印類別', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const getCooperationUnit = async () => {
        const url = '/api/Main/CooperationUnit';

        try {
            const response: ApiResponse<CooperationUnit[]> = await get<CooperationUnit[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.UnitName,
                        value: item.Id,
                    }));
                    unitItems.value = [{ text: '請選擇用印單位', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = () => {
        if (stampApplyForm.value?.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await stampApplyFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/StampApply';
        const data = stampApplyForm.value;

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
        const { valid }= await stampApplyFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/StampApply';
        const data = stampApplyForm.value;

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

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
