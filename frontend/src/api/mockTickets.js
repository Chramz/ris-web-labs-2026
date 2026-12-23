
const delay = (ms = 500) => {
  return new Promise(resolve => setTimeout(resolve, ms))
}

let mockItems = [
  {
    id: 1,
    number: 'Б-101',
    title: 'Волейбол, группа ТРИС-2-23',
    siteId: 1,
    description: 'Тренировка по волейболу',
    status: 'New'
  },
  {
    id: 2,
    number: 'Б-102',
    title: 'Тренировка по баскетболу',
    siteId: 2,
    description: 'Занятие по баскетболу',
    status: 'InProgress'
  }
]

let nextId = 3

export async function mockGetTickets() {
  await delay()

  return {
    ok: true,
    status: 200,
    data: [...mockItems]
  }
}

export async function mockCreateTicket(body) {
  await delay()

  // Ошибка 500 для учебной проверки
  if (body.force500 === true) {
    return {
      ok: false,
      status: 500,
      data: {
        message: 'Внутренняя ошибка сервера'
      }
    }
  }

  // Проверка темы
  if (!body.title || body.title.trim().length < 5) {
    return {
      ok: false,
      status: 400,
      data: {
        message: 'Проверьте поля'
      }
    }
  }

  // Создание записи
  const newItem = {
    id: nextId,
    number: `Б-${100 + nextId}`,
    title: body.title.trim(),
    siteId: Number(body.siteId),
    description: body.description.trim(),
    status: 'New'
  }

  mockItems.push(newItem)
  nextId++

  return {
    ok: true,
    status: 201,
    data: newItem
  }
}
