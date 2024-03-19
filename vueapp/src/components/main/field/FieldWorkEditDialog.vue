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
                <v-form ref="fieldFormRef">
                    <v-container>
                        <v-row justify="center">
                            <v-row no-gutters>
                                <v-col cols="12">
                                    <div class="font-weight-medium">外勤日期</div>
                                </v-col>
                                <v-col cols="6">
                                    <v-text-field v-model="fieldForm.FieldWorkDate"
                                                  :readonly="loading"
                                                  :rules="rules.required"
                                                  placeholder="請填寫外勤日期"
                                                  density="compact"
                                                  variant="outlined"
                                                  type="date"
                                                  hide-details="auto"
                                                  clearable></v-text-field>
                                </v-col>
                                <v-col cols="3">
                                    <v-select v-model="fieldForm.TimeS"
                                              :rules="rules.required"
                                              :readonly="loading"
                                              :items="tItemS"
                                              suffix="時"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"></v-select>
                                </v-col>
                                <v-col cols="3">
                                    <v-select v-model="fieldForm.TimeE"
                                              :rules="rules.required"
                                              :readonly="loading"
                                              :items="tItemE"
                                              suffix="時"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"></v-select>
                                </v-col>
                            </v-row>
                            <v-row>
                                <v-col cols="9">
                                    <div class="font-weight-medium">外勤地點</div>
                                    <v-autocomplete v-model="fieldForm.FieldLocationId"
                                                    :rules="rules.required"
                                                    :items="unitItems"
                                                    item-title="text"
                                                    item-value="value"
                                                    density="compact"
                                                    variant="outlined"
                                                    hide-details="auto"></v-autocomplete>
                                </v-col>
                                <v-col cols="3" class="mt-6">
                                    <v-btn color="secondary" variant="flat" @click="addFieldLocation">新增外勤地點</v-btn>
                                </v-col>
                                <v-col cols="12">
                                    <div class="font-weight-medium">勤務說明</div>
                                    <v-textarea v-model="fieldForm.Memo"
                                                :rules="rules.required2"
                                                placeholder="...請填寫"
                                                clear-icon="mdi-close-circle"
                                                density="compact"
                                                variant="outlined"
                                                hide-details="auto"
                                                clearable>
                                    </v-textarea>
                                </v-col>
                            </v-row>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" size="large" :loading="loading" @click="save">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>


    <FieldLocationEditDialog v-model="fieldLocationEditDialog.visible" @result="fieldLocationDialogResult" :add="fieldLocationEditDialog.add" :edit="fieldLocationEditDialog.edit" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
</template>

<script setup lang="ts">
    import { ref, onMounted, watch } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type FieldWorkViewModel, type FieldLocation, type FieldWork } from '@/types/apiInterface';
    import { type FieldLocationEditDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import MessageDialog from '@/components/MessageDialog.vue';
    import FieldLocationEditDialog from '@/components/main/system/FieldLocationEditDialog.vue';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => FieldWorkViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => FieldWork | null,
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

    const actionMode = ref('');
    const formTitle = ref('');
    const fieldFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const unitItems = ref<SelectedOption[]>([]);
    const tItemS = ref(['09', '10', '11', '12', '13', '14', '15', '16', '17', '18']);
    const tItemE = ref(['09', '10', '11', '12', '13', '14', '15', '16', '17', '18']);
    const fieldForm = ref<FieldWorkViewModel>({
        Id: 0,
        FieldWorkDate: '',
        TimeS: '',
        TimeE: '',
        Memo: '',
        FieldLocationId: 0,
    });
    const fieldLocationData = ref<FieldLocation>({
        Id: 0,
        Location: '',
        Status: '',
        Memo: '',
        UserInfoId: 0
    });
    const fieldLocationEditDialog = ref<FieldLocationEditDialogConfig>({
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


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });


    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增外勤紀錄";
            fieldForm.value = newVal;
            fieldForm.value.TimeS = "09";
            fieldForm.value.TimeE = "18";
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯外勤紀錄";

            fieldForm.value.Id = newVal.Id;
            fieldForm.value.FieldLocationId = newVal.FieldLocationId;
            fieldForm.value.Memo = newVal.Memo;
            fieldForm.value.FieldWorkDate = formatDateToString(newVal.FieldWorkDateS, { pattern: 'YYYY-MM-DD' });
            fieldForm.value.TimeS = new Date(newVal.FieldWorkDateS).getHours().toString().padStart(2, '0');
            fieldForm.value.TimeE = new Date(newVal.FieldWorkDateE).getHours().toString().padStart(2, '0');
        }
    });



    onMounted(async () => {
        await getFieldLocation();
    });

    const getFieldLocation = async () => {
        const url = '/api/Main/FieldLocation';

        try {
            const response: ApiResponse<FieldLocation[]> = await get<FieldLocation[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.Location,
                        value: item.Id,
                    }));
                    unitItems.value = [{ text: '請選擇外勤地點', value: 0 }, ...options];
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
        const { valid } = await fieldFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/FieldWork';
        const data = fieldForm.value;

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
        const { valid } = await fieldFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/FieldWork';
        const data = fieldForm.value;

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

    const addFieldLocation = () => {
        actionMode.value = '新增';
        fieldLocationEditDialog.value.add = Object.assign({}, fieldLocationData.value);
        fieldLocationEditDialog.value.visible = true;
    };

    const fieldLocationDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await getFieldLocation();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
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
