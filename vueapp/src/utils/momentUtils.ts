import moment from 'moment';

interface DateFormatOptions {
    pattern?: string;
    invalidDateValue?: string;
}

const formatDateToString = (value: string, options: DateFormatOptions = {}): string => {
    const { pattern = 'YYYY-MM-DD', invalidDateValue = '' } = options;
    const date = moment(value, 'YYYY-MM-DDTHH:mm:ss');
    return date.isValid() ? date.format(pattern) : invalidDateValue;
};

const parseStringToDateTime = (value: string, options: DateFormatOptions = {}): moment.Moment => {
    const { pattern = 'YYYY-MM-DD', invalidDateValue = '' } = options;
    const date = moment(value, pattern);
    return date.isValid() ? date : moment(invalidDateValue, pattern);
};

export { formatDateToString, parseStringToDateTime };
