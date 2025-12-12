<template>
    <v-stepper v-model="step" flat>
        <v-stepper-header color="secondary">
            <v-stepper-item title="員工基本資料" :value="1" color="secondary" :complete="step > 1" />
            <v-divider></v-divider>
            <v-stepper-item title="員工背景及專業填寫" :value="2" color="secondary" />
        </v-stepper-header>
        <v-divider></v-divider>
        <v-stepper-window>
            <v-stepper-window-item :value="1">
                <v-form ref="personalInfoFormRef" class="mt-8">
                    <v-row no-gutters>
                        <v-col cols="4">
                            <div class="font-weight-bold">帳號</div>
                            <v-select class="mr-2"
                                      v-model="personalInfoForm.UserInfoId"
                                      :rules="rules.required"
                                      :items="userItems"
                                      item-title="text"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined"
                                     :readonly="role==3">
                            </v-select>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-bold">性別</div>
                            <v-select class="mr-2"
                                      v-model="personalInfoForm.Gender"
                                      :rules="rules.required"
                                      :items="genderItems"
                                      item-text="title"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined">
                            </v-select>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-bold">血型</div>
                            <v-select class="mr-2"
                                      v-model="personalInfoForm.BloodType"
                                      :items="bloodItems"
                                      item-text="title"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined">
                            </v-select>
                        </v-col>
                    </v-row>
                    <v-row no-gutters>
                        <v-col cols="3">
                            <div class="font-weight-bold">生日</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.Birth"
                                          :rules="rules.required"
                                          placeholder="請填寫出生年月日"
                                          density="compact"
                                          variant="outlined"
                                          type="date"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">婚姻狀況</div>
                            <v-select class="mr-2"
                                      v-model="personalInfoForm.MaritalStatus"
                                      :items="maritalItems"
                                      item-text="title"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined">
                            </v-select>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">身分證字號</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.IDNo"
                                          :rules="[rules.required, rules.maxLength]"
                                          placeholder="請填寫身分證字號"
                                          density="compact"
                                          variant="outlined"
                                          maxlength="10"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">行動電話</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.MobilePhone"
                                          :rules="[rules.required, rules.maxLength]"
                                          placeholder="請填寫行動電話"
                                          density="compact"
                                          variant="outlined"
                                          clearable
                                          maxlength="10" 
                                          counter >
                            </v-text-field>
                        </v-col>
                    </v-row>
                    <v-row no-gutters>
                        <v-col cols="6">
                            <div class="font-weight-bold">戶籍地址</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.ResidenceAddr"
                                          :rules="rules.required"
                                          placeholder="請填寫戶籍地址"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="6">
                            <div class="font-weight-bold">通訊地址</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.Address"
                                          :rules="rules.required"
                                          placeholder="請填寫通訊地址"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                    </v-row>
                    <v-row no-gutters>
                        <v-col cols="3">
                            <div class="font-weight-bold">緊急聯絡人</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.EmergencyContact"
                                          :rules="rules.required"
                                          placeholder="請填寫緊急聯絡人"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">關係</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.Relationships"
                                          :rules="rules.required"
                                          placeholder="請填寫關係"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">緊急聯絡人市內電話</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.HomePhone"
                                          :rules="[rules.required, rules.maxLength]"
                                          placeholder="請填寫緊急聯絡人市內電話"
                                          density="compact"
                                          variant="outlined"
                                          clearable
                                          maxlength="10" 
                                          counter  >
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">緊急聯絡人行動電話</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.CellPhone"
                                          :rules="[rules.required, rules.maxLength]"
                                          placeholder="請填寫緊急聯絡人行動電話"
                                          density="compact"
                                          variant="outlined"
                                          clearable
                                          maxlength="10" 
                                          counter  >
                            </v-text-field>
                        </v-col>
                    </v-row>
                    <v-row no-gutters>
                        <v-col cols="3">
                            <div class="font-weight-bold">畢業學校</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.CollegeGraduated"
                                          :rules="rules.required"
                                          placeholder="請填寫畢業學校"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">科系</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.Department"
                                          :rules="rules.required"
                                          placeholder="請填寫科系"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">學位</div>
                            <v-select class="mr-2"
                                      v-model="personalInfoForm.Degree"
                                      :rules="rules.required"
                                      :items="degreeItems"
                                      item-text="title"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined">
                            </v-select>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">畢或肄</div>
                            <v-select class="mr-2"
                                      v-model="personalInfoForm.GraduationOrNot"
                                      :rules="rules.required"
                                      :items="graduationItems"
                                      item-text="title"
                                      item-value="value"
                                      density="compact"
                                      variant="outlined">
                            </v-select>
                        </v-col>
                    </v-row>
                    <v-row no-gutters>
                        <v-col cols="3">
                            <div class="font-weight-bold">入校日期</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.EnrollmentDate"
                                          :rules="rules.required"
                                          placeholder="請填寫入校日期"
                                          density="compact"
                                          variant="outlined"
                                          type="date"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="3">
                            <div class="font-weight-bold">離校日期</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.WithdrawalDate"
                                          :rules="rules.required"
                                          placeholder="請填寫離校日期"
                                          density="compact"
                                          variant="outlined"
                                          type="date"
                                          clearable>
                            </v-text-field>
                        </v-col>
                        <v-col cols="6">
                            <div class="font-weight-bold">備註</div>
                            <v-text-field class="mr-2"
                                          v-model="personalInfoForm.Memo"
                                          placeholder="請填寫備註"
                                          density="compact"
                                          variant="outlined"
                                          clearable>
                            </v-text-field>
                        </v-col>
                    </v-row>
                    <v-row no-gutters>
                        <v-col cols="12">
                            <div class="font-weight-bold">畢業證書上傳 (最高學歷)</div>
                            <v-file-input class="mt-4"
                                          v-model="graduatedFile"
                                         :rules="[]"
                                          label="請選擇檔案"
                                          prepend-icon="mdi-paperclip"
                                          density="compact"
                                          variant="outlined">
                            </v-file-input>
                        </v-col>
                        <v-col cols="12" v-if="personalInfoForm.FileName !== ''">
                            <div class="font-weight-bold">附件 :</div>
                            <v-list>
                                <v-list-item-title class="ml-5">
                                    <a href="#" @click="downloadFile(personalInfoForm.Path, personalInfoForm.FileName)">
                                        {{ personalInfoForm.FileName }}
                                    </a>
                                </v-list-item-title>
                            </v-list>
                        </v-col>
                    </v-row>
                </v-form>
            </v-stepper-window-item>
            <v-stepper-window-item :value="2">
                <div class="mt-8">
                   
                    <v-btn class="mb-6 mr-2" prepend-icon="mdi-plus" @click="addWorkExperience">新增工作經歷</v-btn>
                    <v-row v-for="(row, index) in workRows" :key="index" no-gutters>
                        <v-col cols="2" class="mr-2"><v-text-field v-model="row.ServiceUnit" :rules="rules.required"  :error-messages="row.ServiceUnitError" placeholder="請填寫服務單位" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="2" class="mr-2"><v-text-field v-model="row.Position" :rules="rules.required" :error-messages="row.PositionError" placeholder="請填寫職務" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="2" class="mr-2"><v-text-field v-model="row.StartDate" placeholder="請填寫任職年月" density="compact" variant="outlined" type="date" clearable></v-text-field></v-col>
                        <v-col cols="2" class="mr-2"><v-text-field v-model="row.EndDate" placeholder="請填寫離職年月" density="compact" variant="outlined" type="date" clearable></v-text-field></v-col>
                        <v-col cols="2" class="mr-2"><v-text-field v-model="row.ReasonForLeaving" :rules="rules.required" :error-messages="row.ReasonForLeavingError" placeholder="請填寫離職原因" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col class="ma-2"><v-icon color="primary" @click="deleteData(index,'WorkExperience')" size="large">mdi-close-circle-outline</v-icon></v-col>
                    </v-row>

                    <v-btn class="mb-6 mr-2" prepend-icon="mdi-plus" @click="addFamilyBackground">新增家庭成員</v-btn>
                    <v-row v-for="(row, index) in familyRows" :key="index" no-gutters>
                        <v-col cols="3" class="mr-2"><v-text-field v-model="row.RelativeTitle" :rules="rules.required"  :error-messages="row.RelativeTitleError" placeholder="家庭狀況-稱謂" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="3" class="mr-2"><v-text-field v-model="row.Name" :rules="rules.required"  :error-messages="row.NameError" placeholder="家庭狀況-姓名" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="4" class="mr-2"><v-text-field v-model="row.Job" :rules="rules.required"  :error-messages="row.JobError" placeholder="家庭狀況-職業" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col class="ma-2"><v-icon color="primary" @click="deleteData(index,'FamilyBackground')" size="large">mdi-close-circle-outline</v-icon></v-col>
                    </v-row>

                    <v-btn class="mb-6 mr-2" prepend-icon="mdi-plus" @click="addAchievementExperience">新增實績經驗</v-btn>
                    <v-row v-for="(row, index) in achievementRows" :key="index" no-gutters>
                        <v-col cols="3" class="mr-2"><v-text-field v-model="row.ServiceObject" :rules="rules.required"  :error-messages="row.ServiceObjectError" placeholder="請填寫服務對象" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="2" class="mr-2"><v-text-field v-model="row.ProjectName" :rules="rules.required"  :error-messages="row.ProjectNameError" placeholder="請填寫專案名稱" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="2" class="mr-2"><v-text-field v-model="row.Role" :rules="rules.required"  :error-messages="row.RoleError" placeholder="請填寫擔任角色" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="3" class="mr-2"><v-text-field v-model="row.ProjectDate" placeholder="請填寫專案日期" density="compact" variant="outlined" type="date" clearable></v-text-field></v-col>
                        <v-col class="ma-2"><v-icon color="primary" @click="deleteData(index,'AchievementExperience')" size="large">mdi-close-circle-outline</v-icon></v-col>
                    </v-row>

                    <v-btn class="mb-6 mr-2" prepend-icon="mdi-plus" @click="addSkillRecord">新增專長</v-btn>
                    <v-row v-for="(row, index) in skillRows" :key="index" no-gutters>
                        <v-col cols="3" class="mr-2"><v-text-field v-model="row.TechnicalSkill" :rules="rules.required"  :error-messages="row.TechnicalSkillError" placeholder="請填寫技術專長" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col class="ma-2"><v-icon color="primary" @click="deleteData(index,'SkillRecord')" size="large">mdi-close-circle-outline</v-icon></v-col>
                    </v-row>

                    <v-btn class="mb-6 mr-2" prepend-icon="mdi-plus" @click="addCertificate">新增證照</v-btn>
                    <v-row v-for="(row, index) in certificateRows" :key="index" no-gutters>
                        <v-col cols="4" class="mr-2"><v-text-field v-model="row.CertificateName" :rules="rules.required"  :error-messages="row.CertificateNameError" placeholder="請填寫技術證照名稱" density="compact" variant="outlined" clearable></v-text-field></v-col>
                        <v-col cols="3" class="mr-2">
                            <v-file-input v-model="row.FormFilesDTO.Files"                 
                                          label="請上傳證照"
                                          prepend-icon="mdi-paperclip"
                                          density="compact"
                                          variant="outlined">
                            </v-file-input>
                        </v-col>
                        <v-col cols="3">
                            <v-list>
                                <v-list-item-title class="ml-5">
                                    <div class="d-flex font-weight-bold">
                                        附件 : &nbsp;
                                        <a href="#" @click="downloadFile(row.Path, row.FileName)">
                                            {{ row.FileName }}
                                        </a>
                                    </div>
                                </v-list-item-title>
                            </v-list>
                        </v-col>
                        <v-col class="ma-2"><v-icon color="primary" @click="deleteData(index,'Certificate')" size="large">mdi-close-circle-outline</v-icon></v-col>
                    </v-row>
                </div>
            </v-stepper-window-item>
        </v-stepper-window>
    </v-stepper>
    <v-card-actions class="justify-end">
        <v-btn color="secondary" variant="flat" class="me-auto" v-if="step > 1" @click="step--">上一步</v-btn>
        <v-btn color="secondary" variant="flat" v-if="step < 2" @click="save" :loading="loading">建立員工基本資料，下一步</v-btn>
        <v-btn color="secondary" variant="flat" v-if="step > 1 && step < 3" @click="saveBackground" :loading="loading">儲存</v-btn>
        <v-btn color="secondary" variant="outlined" @click="closeDialog" v-if="role !== 3">關閉</v-btn>
    </v-card-actions>
</template>


<script setup lang="ts">
    import { ref, computed, watchEffect, onMounted, watch } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import {
        type PersonalInfo, type PersonalInfoViewModel, type PersonalInfoBackgroundViewModel,
        type FileViewModel, type UserInfo, type WorkExperienceViewModel, type SkillRecordViewModel,
        type FamilyBackgroundViewModel, type AchievementExperienceViewModel, type CertificateViewModel, type UserInfoQueryViewModel
    } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { useStore } from 'vuex';

    const props = defineProps({
        data: {
            type: Object as () => PersonalInfo[] | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'result': [val: Boolean],
        'close': [val: Boolean]
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const store = useStore();
    const step = ref(1);
    const rules = ref(RULES);
    const loading = ref(false);
    const graduatedFile = ref<File[]>([]);
    const personalInfoData = ref<PersonalInfo[] | null>([]);
    const personalInfoFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const personalInfoForm = ref<PersonalInfoViewModel>({
        Id: 0,
        Gender: '',
        BloodType: '',
        Birth: '',
        MaritalStatus: '',
        IDNo: '',
        MobilePhone: '',
        ResidenceAddr: '',
        Address: '',
        EmergencyContact: '',
        Relationships: '',
        HomePhone: '',
        CellPhone: '',
        CollegeGraduated: '',
        Department: '',
        Degree: '',
        GraduationOrNot: '',
        EnrollmentDate: '',
        WithdrawalDate: '',
        Memo: '',
        FileName: '',
        UploadDate: '',
        Path: '',
        UserInfoId: 0
    });
    const userItems = ref<SelectedOption[]>([]);
    const genderItems = ref([
        { title: '請選擇性別', value: '' },
        { title: '男', value: 'M' },
        { title: '女', value: 'F' }
    ]);
    const bloodItems = ref([
        { title: '請選擇血型', value: '' },
        { title: 'A', value: 'A' },
        { title: 'O', value: 'O' },
        { title: 'B', value: 'B' },
        { title: 'AB', value: 'AB' },
        { title: '其他', value: '其他' }
    ]);
    const maritalItems = ref([
        { title: '請選擇婚姻狀況', value: '' },
        { title: '未婚', value: '未婚' },
        { title: '已婚', value: '已婚' }
    ]);
    const graduationItems = ref([
        { title: '請選擇就學狀況', value: '' },
        { title: '畢業', value: '畢業' },
        { title: '肄業', value: '肄業' }
    ]);
    const degreeItems = ref([
        { title: '請選擇學位', value: '' },
        { title: '學士', value: '學士' },
        { title: '碩士', value: '碩士' },
        { title: '博士', value: '博士' }
    ]);
    const defaultWorkExperienceData = ref<WorkExperienceViewModel>({
        Id: 0,
        ServiceUnit: '',
        Position: '',
        StartDate: '',
        EndDate: '',
        ReasonForLeaving: '',
        ServiceUnitError: '',
        PositionError: '',
        ReasonForLeavingError: ''
    });
    const defaultFamilyBackgroundData = ref<FamilyBackgroundViewModel>({
        Id: 0,
        RelativeTitle: '',
        Name: '',
        Job: '',
        RelativeTitleError: '',
        NameError: '',
        JobError: ''
    });
    const defaultAchievementExperienceData = ref<AchievementExperienceViewModel>({
        Id: 0,
        ServiceObject: '',
        ProjectName: '',
        Role: '',
        ProjectDate: '',
        ServiceObjectError: '',
        ProjectNameError: '',
        RoleError: '',
    });
    const defaultSkillRecordData = ref<SkillRecordViewModel>({
        Id: 0,
        TechnicalSkill: '',
        TechnicalSkillError: ''
    });
    const defaultCertificateData = ref<CertificateViewModel>({
        Id: 0,
        CertificateName: '',
        FileName: '',
        Path: '',
        UploadDate: '',
        FormFilesDTO: {
            Files: []
        },
        CertificateNameError: ''
    });
    const workRows = ref<WorkExperienceViewModel[]>([defaultWorkExperienceData.value]);
    const familyRows = ref<FamilyBackgroundViewModel[]>([defaultFamilyBackgroundData.value]);
    const achievementRows = ref<AchievementExperienceViewModel[]>([defaultAchievementExperienceData.value]);
    const skillRows = ref<SkillRecordViewModel[]>([defaultSkillRecordData.value]);
    const certificateRows = ref<CertificateViewModel[]>([defaultCertificateData.value]);


    const personalData = computed(() => {
        return store.state.PersonalData as PersonalInfo;
    });


    watch(() => props.data, (newVal) => {
        if (newVal) {
            personalInfoForm.value = newVal[0];
            personalInfoForm.value.Birth = formatDateToString(personalInfoForm.value.Birth, { pattern: 'YYYY-MM-DD' });
            personalInfoForm.value.WithdrawalDate = formatDateToString(personalInfoForm.value.WithdrawalDate, { pattern: 'YYYY-MM-DD' });
            personalInfoForm.value.EnrollmentDate = formatDateToString(personalInfoForm.value.EnrollmentDate, { pattern: 'YYYY-MM-DD' });

            workRows.value = newVal[0].WorkExperience !== undefined ? newVal[0].WorkExperience.map(work => ({
                ...work,
                StartDate: formatDateToString(work.StartDate, { pattern: 'YYYY-MM-DD' }),
                EndDate: formatDateToString(work.EndDate, { pattern: 'YYYY-MM-DD' }),
                ServiceUnitError: '',
                PositionError: '',
                ReasonForLeavingError: ''
            })) : [];
            familyRows.value = newVal[0].FamilyBackground !== undefined ? newVal[0].FamilyBackground.map(family => ({
                ...family,
                RelativeTitleError: '',
                NameError: '',
                JobError: ''
            })) : [];
            achievementRows.value = newVal[0].AchievementExperience !== undefined ? newVal[0].AchievementExperience.map(achievement => ({
                ...achievement,
                ProjectDate: formatDateToString(achievement.ProjectDate, { pattern: 'YYYY-MM-DD' }),
                ServiceObjectError: '',
                ProjectNameError: '',
                RoleError: ''
            })) : [];
            skillRows.value = newVal[0].SkillRecord !== undefined ? newVal[0].SkillRecord.map(skill => ({
                ...skill,
                TechnicalSkillError: ''
            })) : [];
            certificateRows.value = newVal[0].Certificate !== undefined ? newVal[0].Certificate.map(certificate => ({
                ...certificate,
                FormFilesDTO: {
                    Files: []
                },
                CertificateNameError: ''
            })) : [];
        }
    });

    watchEffect(() => {
        if (personalData.value) {
            personalInfoForm.value = personalData.value;
            personalInfoForm.value.Birth = formatDateToString(personalData.value.Birth, { pattern: 'YYYY-MM-DD' });
            personalInfoForm.value.WithdrawalDate = formatDateToString(personalData.value.WithdrawalDate, { pattern: 'YYYY-MM-DD' });
            personalInfoForm.value.EnrollmentDate = formatDateToString(personalData.value.EnrollmentDate, { pattern: 'YYYY-MM-DD' });
            workRows.value = personalData.value.WorkExperience !== undefined ? personalData.value.WorkExperience.map(work => ({
                ...work,
                StartDate: formatDateToString(work.StartDate, { pattern: 'YYYY-MM-DD' }),
                EndDate: formatDateToString(work.EndDate, { pattern: 'YYYY-MM-DD' }),
                ServiceUnitError: '',
                PositionError: '',
                ReasonForLeavingError: ''
            })) : [];
            familyRows.value = personalData.value.FamilyBackground !== undefined ? personalData.value.FamilyBackground.map(family => ({
                ...family,
                RelativeTitleError: '',
                NameError: '',
                JobError: ''
            })) : [];
            achievementRows.value = personalData.value.AchievementExperience !== undefined ? personalData.value.AchievementExperience.map(achievement => ({
                ...achievement,
                ProjectDate: formatDateToString(achievement.ProjectDate, { pattern: 'YYYY-MM-DD' }),
                ServiceObjectError: '',
                ProjectNameError: '',
                RoleError: ''
            })) : [];
            skillRows.value = personalData.value.SkillRecord !== undefined ? personalData.value.SkillRecord.map(skill => ({
                ...skill,
                TechnicalSkillError: ''
            })) : [];
            certificateRows.value = personalData.value.Certificate !== undefined ? personalData.value.Certificate.map(certificate => ({
                ...certificate,
                FormFilesDTO: {
                    Files: []
                },
                CertificateNameError: ''
            })) : [];
        }
        //else {
        //    //personalInfoForm.value = props.data![0];

        //    personalInfoForm.value.Birth = formatDateToString(personalInfoForm.value.Birth, { pattern: 'YYYY-MM-DD' });
        //    personalInfoForm.value.WithdrawalDate = formatDateToString(personalInfoForm.value.WithdrawalDate, { pattern: 'YYYY-MM-DD' });
        //    personalInfoForm.value.EnrollmentDate = formatDateToString(personalInfoForm.value.EnrollmentDate, { pattern: 'YYYY-MM-DD' });

        //    workRows.value = props.data![0].WorkExperience !== undefined ? props.data![0].WorkExperience.map(work => ({
        //        ...work,
        //        StartDate: formatDateToString(work.StartDate, { pattern: 'YYYY-MM-DD' }),
        //        EndDate: formatDateToString(work.EndDate, { pattern: 'YYYY-MM-DD' })
        //    })) : [];
        //    familyRows.value = props.data![0].FamilyBackground;
        //    achievementRows.value = props.data![0].AchievementExperience !== undefined ? props.data![0].AchievementExperience.map(achievement => ({
        //        ...achievement,
        //        ProjectDate: formatDateToString(achievement.ProjectDate, { pattern: 'YYYY-MM-DD' })
        //    })) : [];
        //    skillRows.value = props.data![0].SkillRecord !== undefined ? props.data![0].SkillRecord : [];
        //    certificateRows.value = props.data![0].Certificate !== undefined ? props.data![0].Certificate.map(certificate => ({
        //        ...certificate,
        //        FormFilesDTO: {
        //            Files: []
        //        }
        //    })) : [];
        //}
    });

    const role = computed(() => {
        console.log('Page_PersonalInfoForm:' + Number(store.getters.getUserGroup));
        return Number(store.getters.getUserGroup);
    });

    onMounted(async () => {
        await getUser();
    });

    const getUser = async () => {
        const url = '/api/Main/UserInfo';
        const param: UserInfoQueryViewModel =
        {
            Id: personalInfoForm.value.UserInfoId,
            UserName:''
        };

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.EnglishName,
                        value: item.Id,
                    }));
                    userItems.value = [{ text: '請選擇員工', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = () => {
        if (personalInfoForm.value.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await personalInfoFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/PersonalInfo';
        const data = personalInfoForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                personalInfoForm.value.Id = response.Data;
                if (graduatedFile.value.length > 0) {
                    await saveFile(personalInfoForm.value.Id);
                }
                else {
                    step.value++;
                }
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
        const { valid } = await personalInfoFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/PersonalInfo';
        const data = personalInfoForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                if (graduatedFile.value.length > 0) {
                    await saveFile(personalInfoForm.value.Id);
                }
                else {
                    step.value++;
                }
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            confirmResult(false);
            console.error(error.message);
        }

        loading.value = false;
    };

    const saveFile = async (Id: number) => {
        const url = '/api/Main/PersonalInfo/UploadFile';
        const formData: FileViewModel = {
            Id: Id,
            FormFilesDTO: {
                Files: graduatedFile.value
            }
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, formData, 'formData');
            if (response.StatusCode === 201) {
                step.value++;
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const downloadFile = async (Path: string, FileName: string) => {
        const url = '/api/Main/PersonalInfo/GetFile';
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

    const saveBackground = async () => {

        const isValid = workRows.value.every(work => {
            return work.ServiceUnit && work.Position && work.ReasonForLeaving;
        }) &&
            familyRows.value.every(work => {
                return work.RelativeTitle && work.Name && work.Job;
            }) &&
            achievementRows.value.every(work => {
                return work.ServiceObject && work.ProjectName && work.Role;
            }) &&
            skillRows.value.every(work => {
                return work.TechnicalSkill;
            }) &&
            certificateRows.value.every(work => {
                return work.CertificateName;
            });              

        if (!isValid) {
            workRows.value.forEach((work) => {
                if (!work.ServiceUnit) { work.ServiceUnitError = '此欄位必填'; }
                if (!work.Position) { work.PositionError = '此欄位必填'; }
                if (!work.ReasonForLeaving) { work.ReasonForLeavingError = '此欄位必填'; }
            });
            familyRows.value.forEach((work) => {
                if (!work.RelativeTitle) { work.RelativeTitleError = '此欄位必填'; }
                if (!work.Name) { work.NameError = '此欄位必填'; }
                if (!work.Job) { work.JobError = '此欄位必填'; }
            });
            achievementRows.value.forEach((work) => {
                if (!work.ServiceObject) { work.ServiceObjectError = '此欄位必填'; }
                if (!work.ProjectName) { work.ProjectNameError = '此欄位必填'; }
                if (!work.Role) { work.RoleError = '此欄位必填'; }
            });
            skillRows.value.forEach((work) => {
                if (!work.TechnicalSkill) { work.TechnicalSkillError = '此欄位必填'; }
            });
            certificateRows.value.forEach((work) => {
                if (!work.CertificateName) { work.CertificateNameError = '此欄位必填'; }
            });
            return;
        }

        loading.value = true;

        const url = '/api/Main/PersonalInfo/Background';
        const formData: PersonalInfoBackgroundViewModel = {
            WorkExperience: workRows.value,
            FamilyBackground: familyRows.value,
            AchievementExperience: achievementRows.value,
            SkillRecord: skillRows.value,
            Certificate: certificateRows.value,
            PersonalInfoId: personalInfoForm.value.Id
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, formData, 'formData');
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

    const checkFile = () => {
        if (personalInfoForm.value.FileName !== '') {
            return true;
        }
        return false;
    };

    const addWorkExperience = () => {
        const newWorkExperience = { ...defaultWorkExperienceData.value };
        workRows.value.push(newWorkExperience);
    };

    const addFamilyBackground = () => {
        const newFamilyBackground = { ...defaultFamilyBackgroundData.value };
        familyRows.value.push(newFamilyBackground);
    };

    const addAchievementExperience = () => {
        const newAchievementExperience = { ...defaultAchievementExperienceData.value };
        achievementRows.value.push(newAchievementExperience);
    };

    const addSkillRecord = () => {
        const newSkillRecord = { ...defaultSkillRecordData.value };
        skillRows.value.push(newSkillRecord);
    };

    const addCertificate = () => {
        const newCertificate = { ...defaultCertificateData.value };
        certificateRows.value.push(newCertificate);
    };

    const deleteData = (index: number, type: string) => {
        switch (type) {
            case 'WorkExperience': workRows.value.splice(index, 1); break;
            case 'FamilyBackground': familyRows.value.splice(index, 1); break;
            case 'AchievementExperience': achievementRows.value.splice(index, 1); break;
            case 'SkillRecord': skillRows.value.splice(index, 1); break;
            case 'Certificate': certificateRows.value.splice(index, 1); break;
            default: return null;
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };

    const closeDialog = () => {
        emit('close', false);
    };
</script>